using Contract.Signs.SignatureApprovals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.Signs.SignatureApprovals
{
    [ApiController]
    [Route("api/signature-approval-receivers/")]
    [Authorize]
    public class SignatureApprovalReceiverController : ISignatureApprovalReceiverService
    {
        private readonly ISignatureApprovalReceiverService _signatureApprovalReceiverService;

        public SignatureApprovalReceiverController(ISignatureApprovalReceiverService signatureApprovalReceiverService)
        {
            _signatureApprovalReceiverService = signatureApprovalReceiverService ?? throw new ArgumentNullException(nameof(signatureApprovalReceiverService));
        }

        [HttpGet("{approvalId}")]
        public async Task<List<SignatureApprovalReceiverDto>> GetListAsync(Guid approvalId)
        {
            return await _signatureApprovalReceiverService.GetListAsync(approvalId);
        }
    }
}
