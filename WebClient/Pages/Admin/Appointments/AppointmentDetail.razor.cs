using Contract;
using Contract.Appointments;
using Contract.DoctorInfos;
using Contract.Services;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Radzen;
using System;
using Color = MudBlazor.Color;

namespace WebClient.Pages.Admin.Appointments
{
    public partial class AppointmentDetail
    {
        public string HeaderTitle = "Appointment Detail";

        public bool IsLoading { get; set; } = true;

        public AppointmentDto Appointment { get; set; } = new AppointmentDto();
        public List<EnumBaseDto> PaymentStatus = new List<EnumBaseDto>();
        public List<EnumBaseDto> BookingAppointmentStatusTypes = new List<EnumBaseDto>();
        public List<DoctorInfoWithNavigationDto> Doctors = new List<DoctorInfoWithNavigationDto>();
        public UpdateAppointmentDto CreateUpdateAppointmentModel = new UpdateAppointmentDto();
        public int? SelectedStatus = null, SelectedPaymentStatus = null;

        [Parameter]
        public string Id { get; set; }

        protected override async Task OnInitializedAsync()
        {

        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                HeaderTitle = L["AppointmentDetail"];
                await GetDoctors();
                await GetAppointment();

                PaymentStatus = Enum.GetValues(typeof(Core.Enum.PaymentStatusType)).Cast<Core.Enum.PaymentStatusType>().ToArray().Select(s => new EnumBaseDto { Value = (int)s, Text = L[$"Enum:PaymentStatusType:{(int)s}"] }).ToList();
                BookingAppointmentStatusTypes = Enum.GetValues(typeof(Core.Enum.BookingAppointmentStatusType)).Cast<Core.Enum.BookingAppointmentStatusType>().ToArray().Select(s => new EnumBaseDto { Value = (int)s, Text = L[$"Enum:BookingAppointmentStatusType:{(int)s}"] }).ToList();

                CreateUpdateAppointmentModel = new UpdateAppointmentDto()
                {
                    Id = Guid.Parse(Id),
                    Status = Appointment.Status,
                    PaymentStatus = Appointment.PaymentStatus,
                    DoctorId = Appointment.DoctorId
                };


                IsLoading = false;
                StateHasChanged();
            }
        }

        public async Task GetAppointment()
        {
            if (!string.IsNullOrEmpty(Id))
            {
                var result = await _appointmentService.GetByIdAsync(Guid.Parse(Id));
                if (result.IsSuccess)
                {
                    Appointment = result.Data;
                    SelectedStatus = (int)Appointment.Status;
                    SelectedPaymentStatus = (int)Appointment.PaymentStatus;
                }
                else
                {
                    NotifyMessage(NotificationSeverity.Error, result.Message, 4000);
                }
            }
        }
        public async Task GetDoctors()
        {
            Doctors = await _doctorInfoService.GetListWithNavigationProperties();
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

        public async Task OnUpdateAppointment()
        {
            try
            {
                CreateUpdateAppointmentModel.PaymentStatus = (PaymentStatusType)Enum.ToObject(typeof(PaymentStatusType), SelectedPaymentStatus.Value);
                CreateUpdateAppointmentModel.Status = (BookingAppointmentStatusType)Enum.ToObject(typeof(BookingAppointmentStatusType), SelectedStatus.Value);

                if(CreateUpdateAppointmentModel.DoctorId == null && Appointment.DoctorInfo != null)
                {
                    CreateUpdateAppointmentModel.DoctorId = Appointment.DoctorInfo.Id;
                }

                var result = await _appointmentService.UpdateAsync(input: CreateUpdateAppointmentModel, id: CreateUpdateAppointmentModel.Id.Value);
                if (result.IsSuccess)
                {
                    NotifyMessage(NotificationSeverity.Success, "Update Success", 4000);
                    await GetAppointment();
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

        public async Task ViewDetailAppointmentInvoice(Guid id)
        {
            string url = $"appointment-detail-invoice/{id}";
            await JS.InvokeAsync<object>("open", url, "_blank");
        }
    }
}