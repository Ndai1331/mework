using Contract.Signs.SignTemplates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.Signs.SignTemplates
{
    [ApiController]
    [Route("api/sign-template-signers/")]
    [Authorize]
    public class SignTemplateSignerController : ISignTemplateSignerService
    {
        private readonly ISignTemplateSignerService _signTemplateSignerService;

        public SignTemplateSignerController(ISignTemplateSignerService signTemplateSignerService)
        {
            _signTemplateSignerService = signTemplateSignerService ?? throw new ArgumentNullException(nameof(signTemplateSignerService));
        }

        [HttpGet("{signTemplateId}")]
        public async Task<List<SignTemplateSignerDto>> GetBySignTemplateIdAsync(int signTemplateId)
        {
            return await _signTemplateSignerService.GetBySignTemplateIdAsync(signTemplateId);
        }
    }
}
