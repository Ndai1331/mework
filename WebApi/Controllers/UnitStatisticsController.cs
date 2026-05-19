using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.UnitStatistics;
using Contract.UnitStatistics;
using Contract.UnitTypes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/unit-statistics/")]
    [Authorize]
    public class UnitStatisticsController : ControllerBase,IUnitStatisticsService
    {
        private UnitStatisticsService _unitStatisticsService;
        
        public UnitStatisticsController(UnitStatisticsService unitStatisticsService)
        {
            _unitStatisticsService = unitStatisticsService;
        }
        
        [HttpPost]
        [Route("get-unit-statistics")]
        public async Task<UnitReviewStatisticsDto> GetUnitReviewStatistics(UnitStatisticsFilter input)
        {
            return await _unitStatisticsService.GetUnitReviewStatistics(input);
        }

        [HttpGet]
        [Route("look-up-unit-types")]
        public async Task<List<UnitTypeDto>> LookUpUnitTypes()
        {
            return await _unitStatisticsService.LookUpUnitTypes();
        }
    }
}