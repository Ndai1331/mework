namespace Contract.Wards
{
    public class WardFilterPagingDto : BaseFilterPagingDto
    {
        public string? CountryCode { get; set; }
        public Guid? ProvinceId { get; set; }
        public Guid? DistrictId { get; set;}
    }
}
