using Core.Enum;

namespace Contract.BloodPressures
{
    public class CreateUpdateBloodPressureDto
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public int HATTMin { get; set; }
        public int HATTMax { get; set; }
        public int HATTrMin { get; set; }
        public int HATTrMax { get; set; }
        public int ODX { get; set; }
        public bool IsDeleted { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? ModifiedBy { get; set; }
        public Guid PatientId { get; set; }
    }
}