using System;

namespace Contract.Provinces
{
    public class CreateUpdateProvinceDto
    {
        public string? CountryCode { get; set; }
        public string? Code { get; set; }
        public string Name { get; set; }
        public int ODX { get; set; }
    }
}