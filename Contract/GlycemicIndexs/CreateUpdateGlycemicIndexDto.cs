using Core.Enum;

namespace Contract.GlycemicIndexs
{
    public class CreateUpdateGlycemicIndexDto
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public bool BeforeEating { get; set; }
        public int Min { get; set; }
        public int Max { get; set; }
        public int ODX { get; set; }
        public bool IsDeleted { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? ModifiedBy { get; set; }
        public Guid PatientId { get; set; }
    }
}