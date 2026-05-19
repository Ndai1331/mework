using Contract;
using Contract.Signs.SignatureApprovals;
using Contract.Specialties;
using Syncfusion.Blazor.Inputs;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebClient.RequestHttp;

namespace WebClient.Service.Signs.SignatureApprovals
{
    public class SignatureApprovalAttachService : ISignatureApprovalAttachService
    {
        public async Task<List<SignatureApprovalAttachDto>> GetListAsync(Guid approvalId)
        {
            return await RequestClient.GetAPIAsync<List<SignatureApprovalAttachDto>>($"signature-approval-attachs/{approvalId}");
        }
    }
}
