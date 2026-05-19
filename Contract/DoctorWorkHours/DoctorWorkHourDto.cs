using Core.Enum;
using Core.Extension;

namespace Contract.DoctorWorkHours
{
	public class DoctorWorkHourDto
	{
		public DoctorWorkHourDto() {
            Id = Guid.NewGuid();
			Slot = 30;
			IsDeleted = false;
        }
		public Guid Id { get; set; }
		public Guid DoctorId { get; set; }
		public EDaysOfWeek DaysOfWeek { get; set; }
		public string DaysOfWeekDecs
		{
			get
			{
				return DaysOfWeek.GetDescriptionOrName();
			}
		}
		public DateTime StartTime { set; get; }
		public DateTime EndTime { set; get; }
		public int Slot { get; set; }
		public int ODX { get; set; }
		public bool IsDeleted { get; set; }
	}
}
