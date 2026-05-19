using System.Collections.Generic;
using System.Threading.Tasks;
using Application.Statistics;
using Contract.Departments;
using Contract.Statistics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/statistics/")]
    [Authorize]
    public class StatisticsController : IStatisticsService
    {
        private StatisticsService _statisticsService;
        
        public StatisticsController(StatisticsService statisticsService)
        {
            _statisticsService = statisticsService;
        }
        
        
        [HttpPost]
        public async Task<DataStatistics> GetStatistics(StatisticFilter filter)
        {
            return await _statisticsService.GetStatistics(filter);
        }
        
        [HttpPost]
        [Route("get-dept-task-performance")]
        public async Task<List<DepartmentTaskDto>> GetDepartmentTaskPerformance(DepartmentTaskFilter filter)
        {
            return await _statisticsService.GetDepartmentTaskPerformance(filter);
        }
    }
}