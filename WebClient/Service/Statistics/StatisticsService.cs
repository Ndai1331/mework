using System.Collections.Generic;
using System.Threading.Tasks;
using Contract.Statistics;
using WebClient.RequestHttp;

namespace WebClient.Service.Statistics
{
    public class StatisticsService : IStatisticsService
    {

        public async Task<DataStatistics> GetStatistics(StatisticFilter filter)
        {
            return await RequestClient.PostAPIAsync<DataStatistics>("statistics",filter);
        }

        public async Task<List<DepartmentTaskDto>> GetDepartmentTaskPerformance(DepartmentTaskFilter filter)
        {
            return await RequestClient.PostAPIAsync<List<DepartmentTaskDto>>("statistics/get-dept-task-performance",filter);
        }
    }
}