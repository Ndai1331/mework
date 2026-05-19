using Blazorise;
using Contract;
using Contract.Appointments;
using Contract.DoctorInfos;
using Contract.Identity.UserManager;
using Contract.Services;
using Contract.Statistics;
using Core.Enum;
using Core.Extension;
using Microsoft.AspNetCore.Http;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using Radzen;
using Radzen.Blazor;
using Color = MudBlazor.Color;
using DateRange = BlazorDateRangePicker.DateRange;

namespace WebClient.Pages.Admin.Appointments
{
    public partial class Appointment
    {
        public string HeaderTitle = "Appointment";

        public StatisticFilter StatisticFilter { get; set; } = new StatisticFilter();
        public DepartmentTaskFilter DeptTaskFilter { get; set; } = new DepartmentTaskFilter();
        public bool IsLoading { get; set; } = true;
        public Dictionary<string, DateRange> DateRanges { get; set; } = new Dictionary<string, DateRange>();
        public (DateTimeOffset? StartDay, DateTimeOffset? EndDay) Timeline = (null, null);
        public List<AppointmentDto> AppointmentList { get; set; } = new List<AppointmentDto>();
        public CreateAppointmentDto CreateUpdateAppointmentModel = new CreateAppointmentDto();
        public RadzenScheduler<AppointmentDto> scheduler;
        public Modal CreateOrUpdateModal;
        public List<UserDto> Patients = new List<UserDto>();
        public List<DoctorInfoWithNavigationDto> Doctors = new List<DoctorInfoWithNavigationDto>();
        public List<ServiceDto> Services = new List<ServiceDto>();
        public List<EnumBaseDto> PaymentStatus = new List<EnumBaseDto>();
        public List<EnumBaseDto> BookingAppointmentStatusTypes = new List<EnumBaseDto>();
        public List<EnumBaseDto> PaymentMethods = new List<EnumBaseDto>();
        private readonly IHttpContextAccessor _httpContextAccessor;

        public int? SelectedStatus = null, SelectedPaymentStatus = null, SelectedPaymentMethods = null, PageSizeSelected = 20;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                HeaderTitle = L["Appointment"];
                await Init();
                IsLoading = false;
                StateHasChanged();
            }
        }

        public async Task Init()
        {
            //+7
            //Timeline.EndDay = Timeline.EndDay.Value.AddDays(7);

            (DateRanges, Timeline.StartDay, Timeline.EndDay) = await BookingGetDateRangePickersWithDefault();
            (StatisticFilter.StartDay, StatisticFilter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);
            (DeptTaskFilter.StartDay, DeptTaskFilter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);
            StatisticFilter.UserId = null;
            await GetAppointments();
            await GetPatients();
            await GetDoctors();
            await GetServices();
            PaymentStatus = Enum.GetValues(typeof(Core.Enum.PaymentStatusType)).Cast<Core.Enum.PaymentStatusType>().ToArray().Select(s => new EnumBaseDto { Value = (int)s, Text = L[$"Enum:PaymentStatusType:{(int)s}"] }).ToList();
            BookingAppointmentStatusTypes = Enum.GetValues(typeof(Core.Enum.BookingAppointmentStatusType)).Cast<Core.Enum.BookingAppointmentStatusType>().ToArray().Select(s => new EnumBaseDto { Value = (int)s, Text = L[$"Enum:BookingAppointmentStatusType:{(int)s}"] }).ToList();
            PaymentMethods = Enum.GetValues(typeof(Core.Enum.EPaymentMethod)).Cast<Core.Enum.EPaymentMethod>().ToArray().Select(s => new EnumBaseDto { Value = (int)s, Text = L[$"Enum:EPaymentMethod:{(int)s}"] }).ToList();
        }
        protected async Task<(Dictionary<string, DateRange> DateRanges, DateTimeOffset StartDay, DateTimeOffset EndDay)>
           BookingGetDateRangePickersWithDefault()
        {
            var dateRanges = await GetDateRangePickers();

            var dateRange = dateRanges.
                FirstOrDefault(x => x.Key == DateRangeType._3MonthsAgo.GetDescriptionOrName()).Value;

            return (dateRanges, dateRange.Start, dateRange.End.AddDays(7));
        }
        public async Task GetAppointments()
        {
            var result = await _appointmentService.GetListAsync(new Contract.BaseFilterByDateTimeDto()
            {
                FromDate = StatisticFilter.StartDay.Value,
                ToDate = StatisticFilter.EndDay.Value
            });

            if (result.IsSuccess)
            {
                AppointmentList = result.Data;
            }
        }

        public async Task GetPatients()
        {
            UserFilterPagingModel model = new UserFilterPagingModel()
            {
                Take = 0,
                RoleName = RoleClaimEnum.PATIENT.ToString()
            };

            var result = await _patientService.GetListByRoles(model);

            if (result.IsSuccess == true)
                Patients = result.Data;
            else
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
        }

        public async Task GetDoctors()
        {
            Doctors = await _doctorInfoService.GetListWithNavigationProperties();
        }

        public async Task GetServices()
        {
            var result = await _serviceService.GetListAsync();
            if (result.IsSuccess)
                Services = result.Data;
        }

        public async Task OnChangedDate()
        {
            (StatisticFilter.StartDay, StatisticFilter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);
            (DeptTaskFilter.StartDay, DeptTaskFilter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);
            await GetAppointments();
        }

        async Task ViewDetailAppointment(Guid id)
        {
            _navigationManager.NavigateTo($"view-appointment-detail/{id}");
        }

        public void ShowCreateOrUpdateModal()
        {
            SelectedStatus = null; SelectedPaymentStatus = null; SelectedPaymentMethods = null;
            CreateUpdateAppointmentModel = new CreateAppointmentDto()
            {

            };
            CreateOrUpdateModal.Show();
        }

        public void HideCreateOrUpdateModal()
        {
            CreateOrUpdateModal.Hide();
        }

        public async Task OnCreateUpdateAppointment()
        {
            try
            {
                CreateUpdateAppointmentModel.PaymentStatus = (PaymentStatusType)Enum.ToObject(typeof(PaymentStatusType), SelectedPaymentStatus.Value);
                CreateUpdateAppointmentModel.Status = (BookingAppointmentStatusType)Enum.ToObject(typeof(BookingAppointmentStatusType), SelectedStatus.Value);
                CreateUpdateAppointmentModel.PaymentMethods = (EPaymentMethod)Enum.ToObject(typeof(EPaymentMethod), SelectedPaymentMethods.Value);


                //get cookie name pm_click , value : {"campaign": "string", "click": "string"}
                var pm_click = _httpContextAccessor.HttpContext.Request.Cookies["pm_click"];
                if (pm_click != null)
                {
                    var pm_click_obj = JsonConvert.DeserializeObject<dynamic>(pm_click);
                    CreateUpdateAppointmentModel.Campaign = pm_click_obj?.campaign;
                    CreateUpdateAppointmentModel.Click = pm_click_obj?.click;
                }

                var result = await _appointmentService.CreateAsync(input: CreateUpdateAppointmentModel);
                if (result.IsSuccess)
                {
                    NotifyMessage(NotificationSeverity.Success, "Create Success", 4000);
                    HideCreateOrUpdateModal();
                    await GetAppointments();
                }
                else
                {
                    NotifyMessage(NotificationSeverity.Error, result.Message, 4000);
                }
            }
            catch (Exception ex)
            {
                NotifyMessage(NotificationSeverity.Error, ex.Message, 4000);
            }

        }
        public Color SetColorByBookingStatus(int type)
        {
            switch (type)
            {
                case (int)BookingAppointmentStatusType.Booking:
                    {
                        return Color.Primary;
                    }
                case (int)BookingAppointmentStatusType.Completed:
                    {
                        return Color.Success;
                    }
                case (int)BookingAppointmentStatusType.Cancelled:
                    {
                        return Color.Error;
                    }
                case (int)BookingAppointmentStatusType.CheckedIn:
                    {
                        return Color.Secondary;
                    }
            }
            return Color.Primary;
        }

        public Color SetColorByPaymentStatus(int type)
        {
            switch (type)
            {
                case (int)PaymentStatusType.Unpaid:
                    {
                        return Color.Error;
                    }
                case (int)PaymentStatusType.Paid:
                    {
                        return Color.Primary;
                    }
            }

            return Color.Primary;
        }


        public void OnServiceChange()
        {
            if (CreateUpdateAppointmentModel.ServiceIds.Count > 0)
            {
                var service = Services.FirstOrDefault(x => x.Id == CreateUpdateAppointmentModel.ServiceIds.FirstOrDefault());
                CreateUpdateAppointmentModel.TotalAmount = service?.Charges ?? 0;
                StateHasChanged();
            }
        }


        async Task ExportToExcel()
        {
            try
            {
                IsLoading = true;

                var result = await _appointmentService.ExportExcel(new Contract.BaseFilterByDateTimeDto()
                {
                    FromDate = StatisticFilter.StartDay.Value,
                    ToDate = StatisticFilter.EndDay.Value
                });

                if (result.IsSuccess)
                {
                    var fileName = $"appointment_{DateTime.Now.ToString("yyyy_MM_dd")}.xlsx";

                    await JS.InvokeVoidAsync("saveAsFile", fileName, Convert.ToBase64String(result.Data));
                }
                else
                    NotifyMessage(NotificationSeverity.Error, result.Message, 2000);

                IsLoading = false;
            }
            catch
            {
                IsLoading = false;
            }
        }

    }
}