using Contract.Signs.SignatureApprovals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.Signs.SignatureApprovals
{
    [ApiController]
    [Route("api/signature-approval-signers/")]
    [Authorize]
    public class SignatureApprovalSignerController : ISignatureApprovalSignerService
    {
        private readonly ISignatureApprovalSignerService _signatureApprovalSignerService;

        public SignatureApprovalSignerController(ISignatureApprovalSignerService signatureApprovalSignerService)
        {
            _signatureApprovalSignerService = signatureApprovalSignerService ?? throw new ArgumentNullException(nameof(signatureApprovalSignerService));
        }

        [HttpGet("{approvalId}")]
        public async Task<List<SignatureApprovalSignerDto>> GetListAsync(Guid approvalId)
        {
            return await _signatureApprovalSignerService.GetListAsync(approvalId);
        }
    }
}
