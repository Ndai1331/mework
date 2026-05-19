using Contract.DoctorWorkHours;
using Contract.Identity.UserManager;

namespace Contract.DoctorInfos
{
    public class CreateUpdateDoctorInfoWithNavigationDto
	{
		public CreateUpdateDoctorInfoDto DoctorInfo { get; set; } = new CreateUpdateDoctorInfoDto();
		public List<Guid> SpecialtyIds { get; set; } = new List<Guid>();
		public List<Guid> ServiceIds { get; set; } = new List<Guid>();
		public List<CreateUpdateDoctorWorKHourDto> DoctorWorkHours { get; set; } = new List<CreateUpdateDoctorWorKHourDto>();
	}
}
