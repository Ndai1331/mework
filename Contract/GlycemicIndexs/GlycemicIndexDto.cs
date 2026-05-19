using Core.Enum;

namespace Contract.GlycemicIndexs
{
    public class GlycemicIndexDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public bool BeforeEating { get; set; }
        public Gender Gender { get; set; }
        public int Min { get; set; }
        public int Max { get; set; }
        public int ODX { get; set; }
        public bool IsDeleted { get; set; }
    }
}