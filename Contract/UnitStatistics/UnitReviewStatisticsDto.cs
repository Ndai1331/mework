using System.Collections.Generic;

namespace Contract.UnitStatistics
{
    public class UnitReviewStatisticsDto
    {
        public List<DataItem> UnitReviewItems { get; set; } = new List<DataItem>();
        public int TotalReview { get; set;} 
        public List<DataItem> DetailUnitReviewItems { get; set; } =new List<DataItem>();
    }
    
    
}