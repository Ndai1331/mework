namespace Contract.Districts
{
    public class DistrictDto
    {
        public Guid Id { get; set; }
        public string? Code { get; set; }
        public string Name { get; set; }
        public int ODX { get; set; }
        public Guid ProvinceId { get; set; }
        public Guid? CreatedBy { get; set; }
        public string ProvinceName{ get; set; }
        public string ProvinceCode { get; set; }
    }
}