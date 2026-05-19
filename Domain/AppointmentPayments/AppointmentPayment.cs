using Core.Enum;
using Domain.AppConfigs;
using Domain.Appointments;
using Domain.Identity.Users;

namespace Domain.AppointmentPayments
{
    public class AppointmentPayment : BaseEntity
    {
        public AppointmentPayment() 
        {
            
        }
        public Guid AppointmentId { get; set; }
        public Appointment Appointment { get; set; }
        public decimal TotalAmount { get; set; }
        public EPaymentMethod PaymentMethods { get; set; }
        public string? PaymentNotes { get; set; }
    }
}