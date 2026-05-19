using Contract.Signs.SignatureApprovals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.Signs.SignatureApprovals
{
    [ApiController]
    [Route("api/signature-approval-departments/")]
    [Authorize]
    public class SignatureApprovalDepartmentController : ISignatureApprovalDepartmentService
    {
        private readonly ISignatureApprovalDepartmentService _signatureApprovalDepartmentService;

        public SignatureApprovalDepartmentController(ISignatureApprovalDepartmentService signatureApprovalDepartmentService)
        {
            _signatureApprovalDepartmentService = signatureApprovalDepartmentService ?? throw new ArgumentNullException(nameof(signatureApprovalDepartmentService));
        }

        [HttpGet("{approvalId}")]
        public async Task<List<SignatureApprovalDepartmentDto>> GetListAsync(Guid approvalId)
        {
            return await _signatureApprovalDepartmentService.GetListAsync(approvalId);
        }
    }
}
