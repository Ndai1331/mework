using System;

namespace Contract.Districts
{
    public class CreateUpdateDistrictDto
    {
        public string? Code { get; set; }
        public string Name { get; set; }
        public Guid? ProvinceId { get; set; }
        public Guid? CreatedBy { get; set; }
        public int ODX { get; set; }
    }
}