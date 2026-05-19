using Domain.AppConfigs;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.GlycemicIndexs
{
    public class GlycemicIndex : BaseEntity 
    {
        public GlycemicIndex() 
        { 
            ODX = 0;
            IsDeleted = false;
        }

        [MaxLength(128)]
        public string Title { get; set; }
        [Column(TypeName = "ntext")]
        public string? Description { get; set; }
        public bool BeforeEating { get; set; }
        public int Min { get; set; }
        public int Max { get; set; }
        public int ODX { get; set; }
        public bool IsDeleted { get; set; }
    }
}