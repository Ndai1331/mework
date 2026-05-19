using Application.DoctorInfos;
using Contract;
using Contract.DoctorInfos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.Doctors
{
    [ApiController]
    [Route("api/doctorInfos/")]
    [Authorize]
    public class DoctorInfoController
    {
        private readonly DoctorInfoService _doctorInfoService;

        public DoctorInfoController(DoctorInfoService doctorInfoService)
        {
            _doctorInfoService = doctorInfoService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<List<DoctorInfoDto>> GetListAsync()
        {
            return await _doctorInfoService.GetListAsync();
        }

        [HttpGet]
		[Route("navigation")]
		public async Task<List<DoctorInfoWithNavigationDto>> GetListWithNavigationProperties()
		{
			return await _doctorInfoService.GetListWithNavigationProperties();
		}

        [HttpGet("navigation-filter/{filter}")]
		public async Task<List<DoctorInfoWithNavigationDto>> GetListWithNavigationPropertiesFilter(string filter)
		{
			return await _doctorInfoService.GetListWithNavigationProperties(new DoctorInfoFilterPagingDto() { FilterText = filter != "string" ? filter: string.Empty });
		}


        [HttpGet]
        [Route("top-rate-doctor")]
        [AllowAnonymous]
        public async Task<List<DoctorInfoWithNavigationDto>> GetTopRateDoctor()
        {
            DoctorInfoFilterPagingDto filter = new DoctorInfoFilterPagingDto()
            {
                Take = 10
            };

            return await _doctorInfoService.GetListWithNavigation2Properties(filter);
        }

        [HttpGet]
		[Route("advance-navigation")]
        [AllowAnonymous]
		public async Task<List<DoctorInfoWithNavigationDto>> GetListWithNavigation2Properties()
		{
            return await _doctorInfoService.GetListWithNavigation2Properties();
		}
        
        [HttpGet]
		[Route("advance-navigation/{doctorId}")]
        [AllowAnonymous]
		public async Task<DoctorInfoWithNavigationDto?> GetListWithNavigation2Properties(Guid doctorId)
		{
            DoctorInfoFilterPagingDto filter = new DoctorInfoFilterPagingDto()
            {
                UserId = doctorId,
                Take = 1
            };

            return (await _doctorInfoService.GetListWithNavigation2Properties(filter)).FirstOrDefault();
		}
        
        [HttpPost]
		[Route("advance-filter")]
        [AllowAnonymous]
		public async Task<DoctorSearchResultDto?> GetListWithNavigation2PropertiesAndPaging(DoctorInfoFilterPagingDto filter)
		{
            return await _doctorInfoService.GetListWithNavigation2PropertiesAndPaging(filter);
		}
        
        [HttpPost]
		[Route("filter")]
        [AllowAnonymous]
		public async Task<List<DoctorInfoDto>> GetListAsync(DoctorInfoFilterPagingDto paging)
        {
			return await _doctorInfoService.GetListAsync(paging);
		}

        [HttpGet]
		[Route("{id}")]
		public async Task<DoctorInfoWithNavigationDto?> GetWithNavigationPropertiesById(Guid id)
		{
            DoctorInfoFilterPagingDto filterPaging = new DoctorInfoFilterPagingDto()
            {
                DoctorInfoId = id,
                Take = 1
            };

            var result = await _doctorInfoService.GetListWithNavigationProperties(filterPaging);

            return result.FirstOrDefault();
		}

        [HttpGet]
		[Route("user/{id}")]
		public async Task<DoctorInfoWithNavigationDto?> GetWithNavigationPropertiesByUserId(Guid id)
		{
            DoctorInfoFilterPagingDto filterPaging = new DoctorInfoFilterPagingDto()
            {
                UserId = id,
                Take = 1
            };

            var result = await _doctorInfoService.GetListWithNavigationProperties(filterPaging);

            return result.FirstOrDefault();
		}

		[HttpPut]
        [Route("{id}")]
        public async Task<DoctorInfoDto> UpdateAsync(CreateUpdateDoctorInfoWithNavigationDto input, Guid id)
        {
            return await _doctorInfoService.UpdateAsync(input, id);
        }

        [HttpPost]
        public async Task<DoctorInfoDto> CreateAsync(CreateUpdateDoctorInfoWithNavigationDto input)
        {
            return await _doctorInfoService.CreateAsync(input);
        }
    }
}
