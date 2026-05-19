using Contract.Signs.SignGroups;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.Signs.SignGroups
{
    [ApiController]
    [Route("api/sign-groups/")]
    [Authorize]
    public class SignGroupController : ISignGroupService
    {
        private readonly ISignGroupService _signGroupService;

        public SignGroupController(ISignGroupService signGroupService)
        {
            _signGroupService = signGroupService ?? throw new ArgumentNullException(nameof(signGroupService));
        }

        [HttpPost]
        public async Task<SignGroupDto> CreateAsync(CreateUpdateSignGroupDto input)
        {
            return await _signGroupService.CreateAsync(input);
        }

        [HttpDelete("{id}")]
        public async Task DeleteAsync(int id)
        {
            await _signGroupService.DeleteAsync(id);
        }

        [HttpGet("{id}")]
        public async Task<SignGroupDto> GetByIdAsync(int id)
        {
            return await _signGroupService.GetByIdAsync(id);
        }

        [HttpGet]
        public async Task<List<SignGroupDto>> GetAllAsync()
        {
            return await _signGroupService.GetAllAsync();
        }

        [HttpPut("{id}")]
        public async Task<SignGroupDto> UpdateAsync(CreateUpdateSignGroupDto input, int id)
        {
            return await _signGroupService.UpdateAsync(input, id);
        }
    }
}
