namespace Contract.DoctorSpecialties
{
    public class CreateUpdateDoctorSpecialtyDto
    {
        public Guid Id { get; set; }
        public Guid DoctorId { get; set; }
        public Guid SpecialtyId { get; set; }
        public int ODX { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsDefault { get; set; }
        public bool IsVisibled { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? ModifiedBy { get; set; }
    }
}
