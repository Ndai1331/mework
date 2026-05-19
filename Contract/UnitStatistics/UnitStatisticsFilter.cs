using System;
using Contract.Base;

namespace Contract.UnitStatistics
{
    public class UnitStatisticsFilter : FilterBase
    {

        public Guid? UnitTypeId { get; set; }
    }
}