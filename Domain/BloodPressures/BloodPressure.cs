using Domain.AppConfigs;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.BloodPressures
{
    public class BloodPressure : BaseEntity 
    {
        public BloodPressure() 
        { 
            ODX = 0;
            IsDeleted = false;
        }

        [MaxLength(128)]
        public string Title { get; set; }
        [Column(TypeName = "ntext")]
        public string? Description { get; set; }
        public int HATTMin { get; set; }
        public int HATTMax { get; set; }
        public int HATTrMin { get; set; }
        public int HATTrMax { get; set; }
        public int ODX { get; set; }
        public bool IsDeleted { get; set; }
    }
}