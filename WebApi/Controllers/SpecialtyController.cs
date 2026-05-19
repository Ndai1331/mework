using Application.Specialties;
using Contract.Specialties;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/specialties/")]
    [Authorize]
    public class SpecialtyController : ISpecialtyService
    {
        private readonly SpecialtyService _specialtyService;

        public SpecialtyController(SpecialtyService specialtyService)
        {
            _specialtyService = specialtyService;
        }


        [HttpPost]
        public async Task<SpecialtyDto> CreateAsync(CreateUpdateSpecialtyDto input)
        {
            return await _specialtyService.CreateAsync(input);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<SpecialtyDto> UpdateAsync(CreateUpdateSpecialtyDto input, Guid id)
        {
            return await _specialtyService.UpdateAsync(input, id);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(Guid id)
        {
            await _specialtyService.DeleteAsync(id);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<List<SpecialtyDto>> GetListAsync()
        {
            return await _specialtyService.GetListAsync();
        }
    }
}
