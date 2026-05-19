namespace Contract.Patients.PatientGlycemicIndexs
{
    public class PatientGlycemicIndexFilterPagingDto : BaseFilterPagingDto
    {
        public Guid PatientId { get; set; }
    }
}
