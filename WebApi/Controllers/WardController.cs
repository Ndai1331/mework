using Application.Wards;
using Contract.Wards;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    [ApiController]
    [Route("api/wards/")]
    [Authorize]
    public class WardController : IWardService
    {
        private WardService _wardService;
        public WardController(WardService wardService)
        {
            _wardService = wardService;
        }
        
        [HttpPost]
        public async Task<WardDto> CreateAsync(CreateUpdateWardDto input)
        {
            return await _wardService.CreateAsync(input);
        }


        [HttpGet]
        [Route("get-by-id/{id}")]
        [AllowAnonymous]
        public async Task<WardDto> GetByIdAsync(Guid id)
        {
            return await _wardService.GetByIdAsync(id);
        }


        [HttpPut]
        [Route("{id}")]
        public async Task<WardDto> UpdateAsync(CreateUpdateWardDto input, Guid id)
        {
            return  await _wardService.UpdateAsync(input,id);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(Guid id)
        {
            await _wardService.DeleteAsync(id);
        }

        [HttpGet]
        public async Task<List<WardDto>> GetListAsync()
        {
            return await _wardService.GetListAsync();
        }

        [HttpPost]
        [Route("filter")]
        [AllowAnonymous]
        public async Task<List<WardDto>> GetListAsync(WardFilterPagingDto filter)
        {
            return await _wardService.GetListAsync(filter);
        }
    }
}