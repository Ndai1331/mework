namespace Contract.DoctorServices
{
	public class DoctorServiceDto
	{
        public Guid Id { get; set; }
		public Guid DoctorId { get; set; }
		public string? DoctorName { get; set; }
		public string? DoctorAvatarUrl { get; set; }
		public string? Specialties { get; set; }
		public Guid ServiceId { get; set; }
		public string? ServiceName { get; set; }
		public int ODX { get; set; }
		public bool IsDeleted { get; set; }
		public bool IsDefault { get; set; }
		public bool IsVisibled { get; set; }
	}
}
