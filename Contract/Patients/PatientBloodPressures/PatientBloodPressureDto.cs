namespace Contract.Patients.PatientBloodPressures
{
    public class PatientBloodPressureDto
    {
        public Guid Id { get; set; }
        public int HATTMin { get; set; }
        public int HATTMax { get; set; }
        public int HATTrMin { get; set; }
        public int HATTrMax { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
