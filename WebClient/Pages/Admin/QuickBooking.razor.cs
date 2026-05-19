using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Blazorise;
using Contract.QuickBookings;
using Contract.DoctorServices;
using Contract.DoctorInfos;
using Core.Enum;
using Microsoft.AspNetCore.Components;

using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Components.Forms;
using Radzen;

using WebClient.LanguageResources;
using Contract.Identity.UserManager;
using Contract.Services;
using Contract.Identity.RoleManager;
using Contract.Positions;
using Contract.Departments;
using Contract.Companies;
using WebClient.Setting;
using WebClient.Exceptions;
using BlazorDateRangePicker;
using Contract.Statistics;
using Microsoft.JSInterop;
using Core.Extension;

namespace WebClient.Pages.Admin
{
    public partial class QuickBooking
    {

        public StatisticFilter StatisticFilter { get; set; } = new StatisticFilter();
        public List<QuickBookingDto> QuickBookings = new List<QuickBookingDto>();
        public List<UserDto> Doctors = new List<UserDto>();
        public QuickBookingDto NewQuickBooking = new QuickBookingDto();
        [Inject]  IMessageService _messageService { get; set; }
        public List<ServiceDto> Services { get; set; } = new List<ServiceDto>();
        public List<ServiceDto> ServiceSelects { get; set; } = new List<ServiceDto>();
        public List<Guid> DoctorServiceIds { get; set; } = new List<Guid>();

        public Dictionary<string, DateRange> DateRanges { get; set; } = new Dictionary<string, DateRange>();
        public (DateTimeOffset? StartDay, DateTimeOffset? EndDay) Timeline = (null, null);
        public bool IsLoading { get; set; } = true;
        public List<DoctorInfoWithNavigationDto> doctorNavigations = new List<DoctorInfoWithNavigationDto>();
        public Modal CreateOrUpdateModal;
        public string HeaderTitle = "QuickBooking";
        public IEnumerable<string> Claims = new List<string>();
        public TimeOnly openDateTime; // initialize somewhere
        public Guid UserLoggedId = Guid.Empty;

        public QuickBooking()
        {
        }
        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["QuickBooking"];
                    UserLoggedId = await GetUserIdAsync();
                    (DateRanges, Timeline.StartDay, Timeline.EndDay) = await BookingGetDateRangePickersWithDefault();
                    (StatisticFilter.StartDay, StatisticFilter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);
                    await GetQuickBookings();
                    await GetServicesAsync();
                    await GetDoctors(null);


                    await GetRoles();
                    await GetCompanies();
                    await GetPositions();
                    await GetDepartments();
                    IsLoading = false;
                    StateHasChanged();
                },ActionType.LoadData,true);
            
            }
        }
protected async Task<(Dictionary<string, DateRange> DateRanges, DateTimeOffset StartDay, DateTimeOffset EndDay)>
           BookingGetDateRangePickersWithDefault()
        {
            var dateRanges = await GetDateRangePickers();

            var dateRange = dateRanges.
                FirstOrDefault(x => x.Key == DateRangeType._3MonthsAgo.GetDescriptionOrName()).Value;

            return (dateRanges, dateRange.Start, dateRange.End.AddDays(7));
        }
        public async Task GetServicesAsync()
        {
            try{
                var result = await _serviceService.GetListAsync();
                if (result.IsSuccess)
                    Services = result.Data;
                else
                    NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
            }catch(Exception ex){
                NotifyMessage(NotificationSeverity.Error, ex.Message, 2000);
            }
           
        }
        public async Task OnChangedDate()
        {
            (StatisticFilter.StartDay, StatisticFilter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);
            await GetQuickBookings();
        }

        public async Task GetDoctors(LoadDataArgs args)
        {
            try{
                string filter = args != null  ? args.Filter : "string";
                doctorNavigations = await _doctorInfoService.GetListWithNavigationPropertiesFilter(filter);
                var result = doctorNavigations != null ? doctorNavigations.Select(x => x.User).ToList() : null;      
                if(result  != null) {
                    Doctors = result;
                }
            }catch(Exception ex){
                NotifyMessage(NotificationSeverity.Error, ex.Message, 2000);
            }
           
        }

        public async Task GetServicesByDoctorId(bool isEdit = false)
        {
            ServiceSelects = new List<ServiceDto>();
            if(!isEdit){
                NewQuickBooking.ServiceId = Guid.Empty;
            }
            if(NewQuickBooking.DoctorId != Guid.Empty)
            {
                var doctorInfo = doctorNavigations.FirstOrDefault(x => x.User.Id == NewQuickBooking.DoctorId);
                if(doctorInfo != null)
                {
                    DoctorServiceIds = doctorInfo.ServiceIds;
                    ServiceSelects = Services.Where(x => DoctorServiceIds.Contains(x.Id)).ToList();
                }
            }
            StateHasChanged();
        }

        public async Task GetQuickBookings()
        {
             try{
                QuickBookings = await _quickBookingService.GetListAsync(new Contract.BaseFilterByDateTimeDto()
                {
                    FromDate = StatisticFilter.StartDay.Value,
                    ToDate = StatisticFilter.EndDay.Value
                });
            }catch(Exception ex){
                NotifyMessage(NotificationSeverity.Error, ex.Message, 2000);
            }
        }

        public async Task CreateOrUpdateQuickBooking()
        {
            if((NewQuickBooking.DoctorId == null  || NewQuickBooking.DoctorId == Guid.Empty)  && (NewQuickBooking.ServiceId == null || NewQuickBooking.ServiceId == Guid.Empty))
            {
                NotifyMessage(NotificationSeverity.Error, "Vui lòng chọn bác sĩ và dịch vụ", 2000);
                return;
            }
            
            if(NewQuickBooking.Id == Guid.Empty)
            {
                NewQuickBooking.Status= QuickBookingStatus.Confirmed;
                NewQuickBooking.CreatedUserId = await GetUserIdAsync();

                await InvokeAsync(async () =>
                {
                    await _quickBookingService.CreateAsync(input: NewQuickBooking);
                    await HideModal();
                    await GetQuickBookings();
                }, ActionType.Create, true);

            }else{
                await InvokeAsync(async () =>
                {
                    NewQuickBooking.UserDate = UserLoggedId;
                    NewQuickBooking.ModifiedUserId = UserLoggedId;
                    await _quickBookingService.UpdateAsync(NewQuickBooking, NewQuickBooking.Id);

            await HideModal();
            await GetQuickBookings();
                }, ActionType.Update, true);
            }

        }


        public async Task DeleteQuickBooking(Guid id)
        {
            await InvokeAsync(async () =>
            {
                var quickBooking = await _quickBookingService.GetByIdAsync(id);
                quickBooking.Status = QuickBookingStatus.Cancelled;
                await _quickBookingService.UpdateAsync(quickBooking, id);
                HideModal();
                await GetQuickBookings();
            },ActionType.Delete,true);
        }

        public async Task ConfirmQuickBooking(Guid id)
        {
            await InvokeAsync(async () =>
            {
                var quickBooking = await _quickBookingService.GetByIdAsync(id);
                quickBooking.Status = QuickBookingStatus.Confirmed;
                await _quickBookingService.UpdateAsync(quickBooking, id);
                HideModal();
                await GetQuickBookings();
            },ActionType.Update,true);
        }

        public async Task ShowDeleteMessage(Guid id)
        {
            if (await _messageService.Confirm("Bạn có chắc chắn hủy lịch?", L["Confirmation"]))
            {
                await DeleteQuickBooking(id);
            }
        }
        public async Task ShowConfirmMessage(Guid id)
        {
            if (await _messageService.Confirm("Bạn có chắc chắn xác nhận lịch?", L["Confirmation"]))
            {
                await ConfirmQuickBooking(id);
            }
        }
        void UpdateTimeToRegisterTime(DateTime? dateTime)
        {
            if (dateTime is null) return;
            //set time to register time 
            NewQuickBooking.RegisterTime = new DateTime(NewQuickBooking.RegisterTime.Year, NewQuickBooking.RegisterTime.Month, NewQuickBooking.RegisterTime.Day, dateTime.Value.Hour, dateTime.Value.Minute, 0);
        }
        public async Task ShowModal(Guid? quickBookingId)
        {
            if(quickBookingId.HasValue && quickBookingId.Value != Guid.Empty)
            {
                var quickBooking = await _quickBookingService.GetByIdAsync(quickBookingId.Value);
                if(quickBooking != null)
                {
                    NewQuickBooking = quickBooking;
                    await GetServicesByDoctorId(true);
                }
            }else{
                NewQuickBooking = new QuickBookingDto();
            }
            //get time only from register time
            openDateTime = new TimeOnly(NewQuickBooking.RegisterTime.Hour, NewQuickBooking.RegisterTime.Minute);
            await CreateOrUpdateModal.Show();
        }

        public async Task HideModal()
        {
            await CreateOrUpdateModal.Hide();
        }



        
        /// user
        public CreateUserDto NewUser { get; set; } = new CreateUserDto();
        public List<RoleDto> Roles = new List<RoleDto>();
        public List<string> RoleNames = new List<string>();
        public List<string> SelectedRoles = new List<string>();
        public List<PositionDto> Positions { get; set; } = new List<PositionDto>();
        public Guid? SelectedPositionId { get; set; }
        public IEnumerable<DepartmentDto> HierarchicalDepartments { get; set; } = new List<DepartmentDto>();
        public List<DepartmentDto> Departments { get; set; } = new List<DepartmentDto>();
        public IEnumerable<object> SelectedDepartments = new List<DepartmentDto>();
        public int? SelectedCompanyId { get; set; }
        public Guid? BookingSelectedId { get; set; }
        public List<CompanyDto> Companies { get; set; } = new List<CompanyDto>();
        public Modal CreateUserModal = new Modal();
        private IBrowserFile SignImageFile { get; set; }
        /// 
        public async Task ShowNewUserModal(Guid bookingId)
        {
            NewUser = new CreateUserDto();
            SelectedRoles = new List<string>();
            SelectedPositionId = null;
            SelectedCompanyId = null;
            SelectedDepartments = new List<DepartmentDto>();
            BookingSelectedId = bookingId;
           await  CreateUserModal.Show();
        }

        public async Task HideNewUserModal()
        {
            NewUser = new CreateUserDto();
           await CreateUserModal.Hide();
        }   

        public async Task GetRoles()
        {
            Roles = await _roleManagerService.GetListAsync();
            RoleNames = Roles.Select(x => x.Name).ToList();
        }

        public async Task GetCompanies()
        {
            Companies = await _companyService.GetListAsync();
        }
        public async Task GetPositions()
        {
            Positions = await _positionService.GetListAsync();
        }

        public async Task GetDepartments()
        {
            Departments = await _departmentService.GetListAsync();
            HierarchicalDepartments = Departments;
            foreach (var item in HierarchicalDepartments)
            {
                var childDepartments = 
                    HierarchicalDepartments.Where(x => x.ParentCode == item.Id).ToList();
                item.ChildDepartment = childDepartments;
            }
            HierarchicalDepartments = HierarchicalDepartments.Where(x => x.ParentCode == null);
            
        }
        
        private async void UploadSignImageFiles(IBrowserFile file)
        {
            await InvokeAsync(
                async () =>
                {
                    SignImageFile = null;
                    if (file.Size > BlazorSetting.Avatar_LENGTH_LIMIT)
                    {
                        throw new FailedOperation(@L["FileSoBig"]);
                    }

                    SignImageFile = file;
                },
                ActionType.UploadFile
            );
        }
        void OnCreateSelectedRoles(object value)
        {
            var selectedRoles = ((IEnumerable<string>) value).ToList();
            NewUser.Roles = selectedRoles;
        }


        public async Task CreateUser()
        {
            await InvokeAsync(async () =>
            {
                NewUser.UserName = NewUser.PhoneNumber;
                NewUser.PositionId = SelectedPositionId;
                NewUser.CompanyId = SelectedCompanyId;
                if (SignImageFile != null)
                {
                    var uploadedFile = await _uploadService.UploadUserSignImage(SignImageFile);
                    NewUser.SignImgageUrl = uploadedFile.URL;
                }
                NewUser.DepartmentIds = (SelectedDepartments.OfType<DepartmentDto>())
                    .Where(x=>x.ChildDepartment.Count == 0)
                    .Select(x=>x.Id).ToList();
                var user = await _userManagerService.CreateUserWithNavigationPropertiesAsync(NewUser);

                var quickBooking = await _quickBookingService.GetByIdAsync(BookingSelectedId.Value);
                quickBooking.UserId = user.Id;
                await _quickBookingService.UpdateAsync(quickBooking, BookingSelectedId.Value);
                HideNewUserModal();
                SignImageFile = null;
                BookingSelectedId = null;
                await GetQuickBookings();   
            }, ActionType.Create, true);
        }


         async Task ExportToExcel()
        {
            try
            {
                IsLoading = true;

                var result = await _quickBookingService.ExportExcel(new Contract.BaseFilterByDateTimeDto()
                {
                    FromDate = StatisticFilter.StartDay.Value,
                    ToDate = StatisticFilter.EndDay.Value
                });

                if (result.IsSuccess)
                {
                    var fileName = $"quickbooking_{DateTime.Now.ToString("yyyy_MM_dd")}.xlsx";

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