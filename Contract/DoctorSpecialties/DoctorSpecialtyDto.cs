namespace Contract.DoctorSpecialties
{
    public class DoctorSpecialtyDto
    {
        public Guid Id { get; set; }
        public Guid DoctorId { get; set; }
        public string? DoctorName { get; set; }
        public Guid SpecialtyId { get; set; }
        public string? SpecialtyName { get; set; }
        public int ODX { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsDefault { get; set; }
        public bool IsVisibled { get; set; }
    }
}
