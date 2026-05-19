using Contract.AppHistories;
using System;
using System.Collections.Generic;

namespace Contract.ICD10s
{
    public class ICD10Dto : BaseDto
    {
        public string DiseaseGroup { get; set; }
        public bool Chromic { get; set; }
        public bool IsVisibled { get; set; }
    }

    public class ICD10SearchResponseDto
    {
        public int TotalItem { set; get; } = 0;
        public List<ICD10Dto> Result { set; get; } = new List<ICD10Dto>();
    }
}