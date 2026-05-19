using Application.Districts;
using Contract.Districts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    [ApiController]
    [Route("api/districts/")]
    [Authorize]
    public class DistrictController : IDistrictService
    {
        private DistrictService _districtService;
        public DistrictController(DistrictService districtService)
        {
            _districtService = districtService;
        }
        
        [HttpPost]
        public async Task<DistrictDto> CreateAsync(CreateUpdateDistrictDto input)
        {
            return await _districtService.CreateAsync(input);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<DistrictDto> UpdateAsync(CreateUpdateDistrictDto input, Guid id)
        {
            return  await _districtService.UpdateAsync(input,id);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(Guid id)
        {
            await _districtService.DeleteAsync(id);
        }

        [HttpGet]
        [Route("{provinceId}")]
        [AllowAnonymous]
        public async Task<List<DistrictDto>> GetListAsync(Guid? provinceId)
        {
            return await _districtService.GetListAsync(provinceId);
        }

        [HttpGet]
        [Route("get-by-id/{id}")]
        [AllowAnonymous]
        public async Task<DistrictDto> GetByIdAsync(Guid id)
        {
            return await _districtService.GetByIdAsync(id);
        }

        [HttpPost]
        [Route("filter")]
        [AllowAnonymous]
        public async Task<List<DistrictDto>> GetListAsync(DistrictFilterPagingDto filter)
        {
            return await _districtService.GetListAsync(filter);
        }
    }
}