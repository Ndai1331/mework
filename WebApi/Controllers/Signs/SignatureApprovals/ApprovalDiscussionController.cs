using Contract.Signs.SignatureApprovals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.Signs.SignatureApprovals
{
    [ApiController]
    [Route("api/approval-discussion/")]
    [Authorize]
    public class ApprovalDiscussionController : IApprovalDiscussionService
    {
        private readonly IApprovalDiscussionService _approvalDiscussionService;

        public ApprovalDiscussionController(IApprovalDiscussionService approvalDiscussionService)
        {
            _approvalDiscussionService = approvalDiscussionService ?? throw new ArgumentNullException(nameof(approvalDiscussionService));
        }

        [HttpPost]
        public async Task<ApprovalDiscussionDto> CreateAsync(CreateUpdateApprovalDiscussionDto input)
        {
            return await _approvalDiscussionService.CreateAsync(input);
        }

        [HttpDelete("{id}")]
        public async Task DeleteAsync(Guid id)
        {
            await _approvalDiscussionService.DeleteAsync(id);
        }

        [HttpGet("{approvalId}")]
        public async Task<List<ApprovalDiscussionDto>> GetListAsync(Guid approvalId)
        {
            return await _approvalDiscussionService.GetListAsync(approvalId);
        }

        [HttpPut("{id}")]
        public async Task<ApprovalDiscussionDto> UpdateAsync(CreateUpdateApprovalDiscussionDto input, Guid id)
        {
            return await _approvalDiscussionService.UpdateAsync(input, id);
        }
    }
}
