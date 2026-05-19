using Domain.DoctorInfos;

namespace Contract.DoctorInfos
{
    public class DoctorSearchResultWithNavigationDto
    {
        public int TotalItems { get; set; }
        public List<DoctorInfoWithNavigation> Items { get; set; } = new List<DoctorInfoWithNavigation>();
    }
}
