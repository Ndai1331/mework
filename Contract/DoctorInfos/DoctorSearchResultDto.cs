namespace Contract.DoctorInfos
{
    public class DoctorSearchResultDto
    {
        public int TotalItems { get; set; }
        public List<DoctorInfoWithNavigationDto> Items { get; set; } = new List<DoctorInfoWithNavigationDto>();
    }
}
