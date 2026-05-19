namespace Contract.Districts
{
    public class DistrictFilterPagingDto : BaseFilterPagingDto
    {
        public string? CountryCode { get; set; }
        public Guid? ProvinceId { get; set; }
    }
}
