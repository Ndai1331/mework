using Contract;
using Contract.Signs.SignatureApprovals;
using Contract.Specialties;
using Syncfusion.Blazor.Inputs;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebClient.RequestHttp;

namespace WebClient.Service.Signs.SignatureApprovals
{
    public class ApprovalDiscussionService : IApprovalDiscussionService
    {
        public async Task<ApprovalDiscussionDto> CreateAsync(CreateUpdateApprovalDiscussionDto input)
        {
            return await RequestClient.PostAPIAsync<ApprovalDiscussionDto>($"approval-discussion", input);
        }

        public async Task DeleteAsync(Guid id)
        {
            await RequestClient.DeleteAPIAsync<ApprovalDiscussionDto>($"approval-discussion/{id}");
        }

        public async Task<List<ApprovalDiscussionDto>> GetListAsync(Guid approvalId)
        {
            return await RequestClient.GetAPIAsync<List<ApprovalDiscussionDto>>($"approval-discussion/{approvalId}");
        }

        public async Task<ApprovalDiscussionDto> UpdateAsync(CreateUpdateApprovalDiscussionDto input, Guid id)
        {
            return await RequestClient.PutAPIAsync<ApprovalDiscussionDto>($"approval-discussion/{id}", input);
        }
    }
}
