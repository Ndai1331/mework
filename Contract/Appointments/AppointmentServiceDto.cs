using Contract.Identity.UserManager;
using Contract.Services;
using Core.Enum;
using Domain.Appointments;
using Domain.Identity.Users;
using Domain.Services;

namespace Contract.Appointments
{
    public class AppointmentServiceDto
    {
        public Guid AppointmentId { get; set; }
        public decimal Charges { get; set; }
        public Guid? ServiceId { get; set; }
        public ServiceDto? Service { get; set; }
        public Guid? DoctorId { get; set; }
        public UserDto? Doctor { get; set; }
    }
}