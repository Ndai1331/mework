namespace Contract.Patients.PatientBMIs
{
    public class PatientBMIFilterPagingDto : BaseFilterPagingDto
    {
        public Guid PatientId { get; set; }
    }
}
