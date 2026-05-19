using Contract.Signs.SignTemplates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.Signs.SignTemplates
{
    [ApiController]
    [Route("api/sign-templates/")]
    [Authorize]
    public class SignTemplateController : ISignTemplateService
    {
        private readonly ISignTemplateService _signTemplateService;

        public SignTemplateController(ISignTemplateService signTemplateService)
        {
            _signTemplateService = signTemplateService ?? throw new ArgumentNullException(nameof(signTemplateService));
        }

        [HttpPost]
        public async Task<SignTemplateDto> CreateAsync(CreateUpdateSignTemplateDto input)
        {
            return await _signTemplateService.CreateAsync(input);
        }

        [HttpDelete("{id}")]
        public async Task DeleteAsync(int id)
        {
            await _signTemplateService.DeleteAsync(id);
        }

        [HttpGet("{id}")]
        public async Task<SignTemplateDto> GetByIdAsync(int id)
        {
            return await _signTemplateService.GetByIdAsync(id);
        }

        [HttpPost("search")]
        public async Task<List<SignTemplateDto>> GetAllAsync(SignTemplateFilter? filter)
        {
            return await _signTemplateService.GetAllAsync(filter);
        }

        [HttpPut("{id}")]
        public async Task<SignTemplateDto> UpdateAsync(CreateUpdateSignTemplateDto input, int id)
        {
            return await _signTemplateService.UpdateAsync(input, id);
        }
    }
}
