using Domain.AppConfigs;
using Domain.Appointments;
using Domain.Identity.Users;
using Domain.Services;

namespace Domain.AppointmentServices
{
    public class AppointmentService : BaseEntity
    {
        public AppointmentService() 
        {
            
        }
        public Guid AppointmentId { get; set; }
        public Appointment Appointment { get; set; }
        public decimal Charges { get; set; }
        public Guid? ServiceId { get; set; }
        public Service? Service { get; set; }
        public Guid? DoctorId { get; set; }
        public User? Doctor { get; set; }
    }
}