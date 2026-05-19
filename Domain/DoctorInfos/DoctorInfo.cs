using Domain.AppConfigs;
using Domain.Identity.Users;
using Domain.StaticFiles;

namespace Domain.DoctorInfos
{
    public class DoctorInfo : BaseEntity
    {
        public DoctorInfo() {
            ODX = 0;
            IsVisibled = true;
        }

        public Guid DoctorId { get; set; }
        public User Doctor { get; set; }
        public string? Skills { get; set; }
        public string? Profile { set; get; }
        public string? Biography { get; set; }
        public int ODX { get; set; }
        public bool IsVisibled { get; set; }

        public Guid? ImageId { get; set; }
        public StaticFile ImageFile { set; get; }
    }
}
