using System;
using System.Collections.Generic;

namespace Contract.Countrys
{
    public class CountryDto
    {
        public Guid Id { get; set; }
        public string? Code { get; set; }
        public string CountryCode { get; set; }
        public string Name { get; set; }
        public int ODX { get; set; }
        public string TextValue { get { return Code + " - " + Name; } }

    }
}