using Core.Enum;

namespace Contract.BMIs
{
    public class CreateUpdateBMIDto
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public Gender Gender { get; set; }
        public int Min { get; set; }
        public int Max { get; set; }
        public int ODX { get; set; }
        public bool IsDeleted { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? ModifiedBy { get; set; }
        public Guid PatientId { get; set; }
    }
}