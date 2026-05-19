using Domain.AppConfigs;
using Domain.Identity.Users;
using Domain.Services;

namespace Domain.DoctorServices
{
	public class DoctorService : BaseEntity
	{
		public DoctorService()
		{
			ODX = 0;
			IsDeleted = false;
			IsDefault = false;
			IsVisibled = true;
		}

		public Guid DoctorId { get; set; }
		public User Doctor { get; set; }
		public Guid ServiceId { get; set; }
		public Service Service { get; set; }
		public int ODX { get; set; }
		public bool IsDeleted { get; set; }
		public bool IsDefault { get; set; }
		public bool IsVisibled { get; set; }
	}
}
