using System;

namespace Contract.ICD10s
{
    public class CreateUpdateICD10Dto
    {
        public string? Code { get; set; }
        public string Name { get; set; }
        public int ODX { get; set; }
        public string DiseaseGroup { get; set; }
        public bool Chromic { get; set; }
        public bool IsVisibled { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? ModifiedBy { set; get; }
    }
}