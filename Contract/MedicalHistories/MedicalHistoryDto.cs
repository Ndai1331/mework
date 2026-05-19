namespace Contract.MedicalHistories
{
    public class MedicalHistoryDto
    {
        public Guid Id { get; set; }
        public DateTime Date { set; get; }
        public string DiseaseName { get; set; } = string.Empty;
        public string Treatments { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public Guid PatientId { get; set; }
    }
}
