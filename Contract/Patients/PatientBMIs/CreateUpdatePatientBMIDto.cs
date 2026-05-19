using System.ComponentModel.DataAnnotations;

namespace Contract.Patients.PatientBMIs
{
    public class CreateUpdatePatientBMIDto
    {
        public Guid PatientId { get; set; }
        [Required(ErrorMessage = "Chưa nhập cân nặng!")]
        public int Weight { get; set; }
        [Required(ErrorMessage = "Chưa nhập chiều cao!")]
        public int Height { get; set; }
    }
}
