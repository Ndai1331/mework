namespace Contract.Patients.PatientBMIs
{
    public class PatientBMIDto
    {
        public Guid Id { get; set; }
        public int Weight { get; set; }
        public int Height { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsDeleted { get; set; }
    }
}
