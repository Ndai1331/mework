using System;
using System.Collections.Generic;

namespace Contract.Provinces
{
    public class ProvinceDto
    {
        public Guid Id { get; set; }
        public string? CountryCode { get; set; }
        public string? Code { get; set; }
        public string Name { get; set; }
        public int ODX { get; set; }
        
    }
}