namespace Contract.Patients.PatientBloodPressures
{
    public class PatientBloodPressureFilterPagingDto : BaseFilterPagingDto
    {
        public Guid PatientId { get; set; }
    }
}
