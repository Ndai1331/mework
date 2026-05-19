using Core.Enum;

namespace Contract.Appointments
{
    public class AppointmentPaymentDto
    {
        public Guid AppointmentId { get; set; }
        public decimal TotalAmount { get; set; }
        public EPaymentMethod PaymentMethods { get; set; }
        public string? PaymentNotes { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}