using System;

namespace Contract.BloodTypes
{
    public class CreateUpdateBloodTypeDto
    {
        public string? Code { get; set; }
        public string Name { get; set; }
        public int ODX { get; set; }
    }
}