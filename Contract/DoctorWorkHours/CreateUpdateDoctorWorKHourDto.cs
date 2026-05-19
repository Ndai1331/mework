using Core.Enum;

namespace Contract.DoctorWorkHours
{
	public class CreateUpdateDoctorWorKHourDto
	{
		public Guid DoctorId { get; set; }
		public EDaysOfWeek DaysOfWeek { get; set; }
		public int StartHour { get; set; }
		public int StartMinute { get; set; }
		public int EndHour { get; set; }
		public int EndMinute { get; set; }
		public int Slot { get; set; }
		public int ODX { get; set; }
		public bool IsDeleted { get; set; }
		public Guid? CreatedBy { get; set; }
		public Guid? ModifiedBy { get; set; }
	}
}
