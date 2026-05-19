using System.ComponentModel.DataAnnotations;

namespace Contract.Patients.PatientGlycemicIndexs
{
    public class CreateUpdatePatientGlycemicIndexDto
    {
        public Guid PatientId { get; set; }
        [Required(ErrorMessage = "Chưa nhập giá trị thấp nhất!")]
        public int Min { set; get; }
        [Required(ErrorMessage = "Chưa nhập giá trị cao nhất!")]
        public int Max { set; get; }
        public bool BeforeEating { set; get; } = false;
    }
}
