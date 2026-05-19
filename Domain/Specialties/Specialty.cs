using Domain.AppConfigs;
using Domain.DoctorServices;
using Domain.DoctorSpecialties;
using Domain.StaticFiles;

namespace Domain.Specialties
{
    public class Specialty : BaseEntity
    {
        public Specialty() {
            ODX = 0;
            IsDeleted = false;
            IsDefault = false;
            IsVisibled = false;
        }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? ImageUrl { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int ODX { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsDefault { get; set; }
        public bool IsVisibled { get; set; }

        public Guid? ImageId { get; set; }
        public StaticFile ImageFile { get; set; }

        // Doctor specialties
        public List<DoctorSpecialty> DoctorSpecialties { get; set; }
    }
}
