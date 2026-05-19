using Contract.Departments;
using Contract.Identity.UserManager;
using Contract.Positions;
using Contract.Services;
using Contract.Specialties;
using Contract.UnitStatistics;
using Contract.UserReviews;

namespace Contract.DoctorInfos
{
	public class DoctorInfoWithNavigationDto
	{
		public UserDto User { get; set; } = new UserDto();
		public DoctorInfoDto DoctorInfo { get; set; } = new DoctorInfoDto();
		public List<Guid> SpecialtyIds { get; set; } = new List<Guid>();
		public List<Guid> ServiceIds { get; set; } = new List<Guid>();
		public List<DepartmentDto> Departments { get; set; } = new List<DepartmentDto>();
		public PositionDto? Position { get; set; }
		public List<SpecialtyDto>? Specialties { get; set; }
		public List<ServiceDto>? Services { get; set; }
		public List<UserReviewDto>? UserReviews { get; set; }
        public int AppointmentCount { get; set; }
        public double ReviewRate { get; set; } = 0;
        public int TotalReview { get; set; } = 0;
    }

	public class ReportDashBoardDto
	{
        public List<DataItem> Data { get; set; } = new List<DataItem>();
        public List<DoctorInfoWithNavigationDto> Top10Doctor { get; set; } = new List<DoctorInfoWithNavigationDto>();
        public int TotalService { get; set; } = 0;
        public int TotalPatient { get; set; } = 0;
        public int TotalDoctor { get; set; } = 0;
        public decimal TotalAmount { get; set; } = 0;
        public int TotalAppointment { get; set; } = 0;
    }
}
