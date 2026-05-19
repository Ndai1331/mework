using Domain.AppConfigs;

namespace Domain.ICD10s
{
    public class ICD10 : BaseEntity
    {
        public ICD10() 
        { 
            ODX = 0;
        }

        public string Code { get; set; }
        public string Name { get; set; }
        public string DiseaseGroup { get; set; }
        public bool Chromic { get; set; }
        public int ODX { get; set; }
        public bool IsVisibled { get; set; }
    }
}