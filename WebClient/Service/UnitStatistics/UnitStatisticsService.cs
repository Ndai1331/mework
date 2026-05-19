using System.Collections.Generic;
using System.Threading.Tasks;
using Contract.UnitStatistics;
using Contract.UnitTypes;
using WebClient.RequestHttp;

namespace WebClient.Service.UnitStatistics
{
    public class UnitStatisticsService : IUnitStatisticsService
    {
        public async Task<UnitReviewStatisticsDto> GetUnitReviewStatistics(UnitStatisticsFilter input)
        {
            return await RequestClient.PostAPIAsync<UnitReviewStatisticsDto>($"unit-statistics/get-unit-statistics/",input);
        }

        public async Task<List<UnitTypeDto>> LookUpUnitTypes()
        {
            return await RequestClient.GetAPIAsync<List<UnitTypeDto>>($"unit-statistics/look-up-unit-types");
        }
    }
}