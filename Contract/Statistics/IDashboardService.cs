using System.Collections.Generic;
using System.Threading.Tasks;

namespace Contract.Statistics
{
    public interface IStatisticsService
    {
        public Task<Statistics.DataStatistics> GetStatistics(StatisticFilter filter);

        public Task<List<DepartmentTaskDto>> GetDepartmentTaskPerformance(DepartmentTaskFilter filter);

    }
}