using Contract.Identity.UserManager;
using Core.Enum;

namespace Contract.Appointments
{
    public class AppointmentDto
    {
        public Guid Id { get; set; }
        public Guid PatientId { get; set; }
        public Guid DoctorId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string PatientPhone { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public PaymentStatusType PaymentStatus { get; set; }
        public BookingAppointmentStatusType Status { get; set; }
        public string? MedicalCheckUpCode { get; set; }
        public string? AppointmentNotes { get; set; }
        public DateTime AppointmentDate { get; set; }

        public string? TransactionId { get; set; }

        public UserDto PatientInfo { get; set; }
        public UserDto DoctorInfo { get; set; }
        public AppointmentPaymentDto AppointmentPayment { get; set; }
        public List<AppointmentServiceDto> Services { get; set; }

        public DateTime CreatedDate { get; set; }
        public string? Campaign { get; set; }
        public string? Click { get; set; }
    }
    public class AppointmentExportDto
    {
        public Guid Id { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string? AppointmentDate { get; set; }
        public string? Status { get; set; }
        public string? PaymentStatus { get; set; }
        public string? Campaign { get; set; }
        public string? Click { get; set; }
    }
}
