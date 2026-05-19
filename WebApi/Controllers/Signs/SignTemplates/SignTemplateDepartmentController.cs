using Contract.Signs.SignTemplates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.Signs.SignTemplates
{
    [ApiController]
    [Route("api/sign-template-departments/")]
    [Authorize]
    public class SignTemplateDepartmentController : ISignTemplateDepartmentService
    {
        private readonly ISignTemplateDepartmentService _signTemplateDepartmentService;

        public SignTemplateDepartmentController(ISignTemplateDepartmentService signTemplateDepartmentService)
        {
            _signTemplateDepartmentService = signTemplateDepartmentService ?? throw new ArgumentNullException(nameof(signTemplateDepartmentService));
        }

        [HttpGet("{signTemplateId}")]
        public async Task<List<SignTemplateDepartmentDto>> GetBySignTemplateIdAsync(int signTemplateId)
        {
            return await _signTemplateDepartmentService.GetBySignTemplateIdAsync(signTemplateId);
        }
    }
}
