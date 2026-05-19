namespace Contract.Specialties
{
    public class SpecialtyDto
    {
        public Guid Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? ImageUrl { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int ODX { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsDefault { get; set; }
        public bool IsVisibled { get; set; }

        public Guid? ImageId { get; set; }
    }
}
