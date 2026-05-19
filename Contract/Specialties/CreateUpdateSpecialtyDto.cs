namespace Contract.Specialties
{
    public class CreateUpdateSpecialtyDto
    {
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? ImageUrl { get; set; }
        public Guid? ImageId { get; set; }
        public string Description { get; set; } = string.Empty;
        public int ODX { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsDefault { get; set; }
        public bool IsVisibled { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? ModifiedBy { get; set; }
    }
}
