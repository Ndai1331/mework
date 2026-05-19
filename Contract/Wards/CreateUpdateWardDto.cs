using System;

namespace Contract.Wards
{
    public class CreateUpdateWardDto
    {
        public string? Code { get; set; }
        public string Name { get; set; }
        public Guid? DistrictId { get; set; }
        public Guid? CreatedBy { get; set; }
        public int ODX { get; set; }
    }
}