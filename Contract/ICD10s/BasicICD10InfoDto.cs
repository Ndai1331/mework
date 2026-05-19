using System;

namespace Contract.ICD10s
{
    public class BasicICD10InfoDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
    }
}