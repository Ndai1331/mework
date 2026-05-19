using System.ComponentModel.DataAnnotations;

namespace Contract.MedicalHistories
{
    public class CreateUpdateMedicalHistoryDto
    {
        [Required(ErrorMessage = "Please enter Date")]
        public DateTime Date { set; get; } = DateTime.Now;
        [Required(ErrorMessage = "Please enter Disease name")]
        public string DiseaseName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please enter Treatments")]
        public string Treatments { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please enter Notes")]
        public string Notes { get; set; } = string.Empty;
        public Guid PatientId { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? ModifiedBy { get; set; }
    }
}
