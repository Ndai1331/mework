using System;
using System.Collections.Generic;

namespace Contract.BloodTypes
{
    public class BloodTypeDto
    {
        public Guid Id { get; set; }
        public string? Code { get; set; }
        public string Name { get; set; }
        public int ODX { get; set; }
        
    }
}