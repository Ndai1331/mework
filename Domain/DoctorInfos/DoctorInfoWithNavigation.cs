using Domain.Departments;
using Domain.DoctorServices;
using Domain.DoctorSpecialties;
using Domain.DoctorWorkHours;
using Domain.Identity.Users;
using Domain.Positions;
using Domain.UserReviews;

namespace Domain.DoctorInfos
{
	public class DoctorInfoWithNavigation
	{
		public User User { get; set; }
		public DoctorInfo DoctorInfo { get; set; }
		public List<DoctorSpecialty> DoctorSpecialties { get; set; }
		public List<DoctorService>? DoctorServices { get; set; }
		public List<DoctorWorkHour> DoctorWorkHours { get; set; }
		public List<Department> Departments { get; set; }
		public List<UserReview>? UserReviews { get; set; }
        public Position? Position { get; set; }
		public int AppointmentCount { get; set; }
    }
}
