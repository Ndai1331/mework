using Core.Enum;
using Domain.AppConfigs;
using Domain.AppointmentPayments;
using Domain.AppointmentServices;
using Domain.Identity.Users;

namespace Domain.Appointments
{
    public class Appointment : BaseEntity
    {
        public Appointment()
        {
            AppointmentDate = DateTime.Now;
            IsDeleted = false;
            TotalAmount = 0;
            Title = string.Empty;
        }
        public Guid PatientId { get; set; }
        public User Patient { get; set; }
        public string Title { get; set; }
        public decimal TotalAmount { get; set; }
        public PaymentStatusType PaymentStatus { get; set; }
        public BookingAppointmentStatusType Status { get; set; }
        public string? MedicalCheckUpCode { get; set; }
        public string? AppointmentNotes { get; set; }
        public DateTime AppointmentDate { get; set; }
        public bool IsDeleted { get; set; }
        public List<AppointmentPayment> AppointmentPayments { get; set; }
        public List<AppointmentService> AppointmentServices { get; set; }
        public string? TransactionId { get; set; }
        public string? Campaign { get; set; }
        public string? Click { get; set; }
    }
}
