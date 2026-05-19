using Domain.AppConfigs;
using Domain.Identity.Users;
using Domain.Specialties;

namespace Domain.DoctorSpecialties
{
    public class DoctorSpecialty : BaseEntity
    {
        public DoctorSpecialty()
        {
            ODX = 0;
            IsDeleted = false;
            IsDefault = false;
            IsVisibled = true;
        }
        public Guid DoctorId { get; set; }
        public User Doctor { get; set; }
        public Guid SpecialtyId { get; set; }
        public Specialty Specialty { get; set; }
        public int ODX { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsDefault { get; set; }
        public bool IsVisibled { get; set; }
    }
}
