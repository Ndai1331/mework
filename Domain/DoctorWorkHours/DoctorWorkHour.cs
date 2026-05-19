using Core.Enum;
using Domain.AppConfigs;
using Domain.Identity.Users;

namespace Domain.DoctorWorkHours
{
    public class DoctorWorkHour : BaseEntity
    {
        public Guid DoctorId { get; set; }
        public User Doctor { get; set; }
        public EDaysOfWeek DaysOfWeek { get; set; }
        public int StartHour { get; set; }
        public int StartMinute { get; set; }
        public int EndHour { get; set; }
        public int EndMinute { get; set; }
        public int Slot { get; set; }
        public int ODX { get; set; }
        public bool IsDeleted { get; set; }
    }
}
