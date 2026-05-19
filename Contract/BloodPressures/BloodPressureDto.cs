using Core.Enum;

namespace Contract.BloodPressures
{
    public class BloodPressureDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public int HATTMin { get; set; }
        public int HATTMax { get; set; }
        public int HATTrMin { get; set; }
        public int HATTrMax { get; set; }
        public int ODX { get; set; }
        public bool IsDeleted { get; set; }
    }
}