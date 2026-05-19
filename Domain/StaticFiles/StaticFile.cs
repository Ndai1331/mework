using Core.Enum;
using Domain.AppConfigs;
using Domain.DoctorInfos;
using Domain.Services;
using Domain.ServiceTypes;
using Domain.Specialties;
using Domain.TaskFiles;

namespace Domain.StaticFiles
{
    public class StaticFile
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public string Extension { get; set; }
        public string URL { get; set; }
        public string Path { get; set; }
        public FileTypes FileType { get; set; } = FileTypes.Unknown;

        public List<AppConfig> AppConfigLogos { get; set; }

        public List<AppConfig> AppConfigIcons { get; set; }

        public List<TaskFile> TaskFiles { get; set; }
        public List<Service> Services { get; set; }
        public List<ServiceType> ServiceTypes { get; set; }
        public List<Specialty> Specialties { get; set; }
        public List<DoctorInfo> DoctorInfos { get; set; }

    }
}