using System.Collections.Generic;
using System.Threading.Tasks;
using Contract.UnitTypes;

namespace Contract.UnitStatistics
{
    public interface IUnitStatisticsService
    {
       Task<UnitReviewStatisticsDto> GetUnitReviewStatistics(UnitStatisticsFilter input);
       Task<List<UnitTypeDto>> LookUpUnitTypes();
    }
}