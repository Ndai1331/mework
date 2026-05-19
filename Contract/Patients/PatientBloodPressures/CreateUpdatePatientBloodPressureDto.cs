using System.ComponentModel.DataAnnotations;

namespace Contract.Patients.PatientBloodPressures
{
    public class CreateUpdatePatientBloodPressureDto
    {
        public Guid PatientId { get; set; }
        [Required(ErrorMessage = "Chưa nhập huyết áp tâm thu dưới!")]
        public int HATTMin { get; set; }
        [Required(ErrorMessage = "Chưa nhập huyết áp tâm thu trên!")]
        public int HATTMax { get; set; }
        [Required(ErrorMessage = "Chưa nhập huyết áp tâm trương dưới!")]
        public int HATTrMin { get; set; }
        [Required(ErrorMessage = "Chưa nhập huyết áp tâm trương trên!")]
        public int HATTrMax { get; set; }
    }
}
