using Contract.Signs.SignatureApprovals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.Signs.SignatureApprovals
{
    [ApiController]
    [Route("api/signature-approval-attachs/")]
    [Authorize]
    public class SignatureApprovalAttachController : ISignatureApprovalAttachService
    {
        private readonly ISignatureApprovalAttachService _signatureApprovalAttachService;

        public SignatureApprovalAttachController(ISignatureApprovalAttachService signatureApprovalAttachService)
        {
            _signatureApprovalAttachService = signatureApprovalAttachService ?? throw new ArgumentNullException(nameof(signatureApprovalAttachService));
        }

        [HttpGet("{approvalId}")]
        public async Task<List<SignatureApprovalAttachDto>> GetListAsync(Guid approvalId)
        {
            return await _signatureApprovalAttachService.GetListAsync(approvalId);
        }
    }
}
