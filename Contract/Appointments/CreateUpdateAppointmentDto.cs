using Core.Enum;
using System.ComponentModel.DataAnnotations;

namespace Contract.Appointments
{
    public class CreateAppointmentDto
    {
        public CreateAppointmentDto()
        {
            AppointmentDate = DateTime.Now;
            TotalAmount = 0;
            Title = string.Empty;
        }
        public Guid? Id { get; set; }
        [Required]
        public Guid PatientId { get; set; }
        public Guid? DoctorId { get; set; }
        public string Title { get; set; }
        public decimal TotalAmount { get; set; }
        public List<Guid> ServiceIds { get; set; }
        public EPaymentMethod PaymentMethods { get; set; }
        [Required]
        public PaymentStatusType PaymentStatus { get; set; }
        [Required]
        public BookingAppointmentStatusType Status { get; set; }
        public string? MedicalCheckUpCode { get; set; }
        public string? AppointmentNotes { get; set; }
        public string? PaymentNotes { get; set; }
        public string? TransactionId { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }


        public string? Campaign { get; set; }
        public string? Click { get; set; }
    }



    public class UpdateAppointmentDto
    {
        public Guid? Id { get; set; }
        public Guid? DoctorId { get; set; }
        [Required]
        public PaymentStatusType PaymentStatus { get; set; }
        [Required]
        public BookingAppointmentStatusType Status { get; set; }

        public string? MedicalCheckUpCode { get; set; }
        public string? Note { set; get; }
    }
}