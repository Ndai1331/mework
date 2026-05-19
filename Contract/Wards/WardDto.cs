namespace Contract.Wards
{
    public class WardDto
    {
        public Guid Id { get; set; }
        public string? Code { get; set; }
        public string Name { get; set; }
        public int ODX { get; set; }
        public Guid DistrictId { get; set; }
        public Guid? CreatedBy { get; set; }
        public string DistrictName{ get; set; }
        public string DistrictCode { get; set; }
        public Guid ProvinceId { get; set; }
        public string ProvinceName { get; set; }
        public string ProvinceCode { get; set; }
    }
}