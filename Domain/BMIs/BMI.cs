using Domain.AppConfigs;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.BMIs
{
    public class BMI : BaseEntity 
    {
        public BMI() 
        { 
            ODX = 0;
            IsDeleted = false;
        }

        [MaxLength(128)]
        public string Title { get; set; }
        [Column(TypeName = "ntext")]
        public string? Description { get; set; }
        public int Gender { get; set; }
        public int Min { get; set; }
        public int Max { get; set; }
        public int ODX { get; set; }
        public bool IsDeleted { get; set; }
    }
}