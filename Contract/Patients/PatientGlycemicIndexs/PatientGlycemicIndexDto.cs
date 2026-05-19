namespace Contract.Patients.PatientGlycemicIndexs
{
    public class PatientGlycemicIndexDto
    {
        public Guid Id { set; get; }
        public int Min { set; get; }
        public int Max { set; get; }
        public bool BeforeEating { set; get; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
