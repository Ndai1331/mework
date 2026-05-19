using System;

namespace Contract.Countrys
{
    public class CreateUpdateCountryDto
    {
        public string? Code { get; set; }
        public string CountryCode { get; set; }
        public string Name { get; set; }
        public int ODX { get; set; }
    }
}