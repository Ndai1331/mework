using Contract;
using Contract.Signs.SignatureApprovals;
using Contract.Specialties;
using Syncfusion.Blazor.Inputs;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebClient.RequestHttp;

namespace WebClient.Service.Signs.SignatureApprovals
{
    public class SignatureApprovalReceiverService : ISignatureApprovalReceiverService
    {
        public async Task<List<SignatureApprovalReceiverDto>> GetListAsync(Guid approvalId)
        {
            return await RequestClient.GetAPIAsync<List<SignatureApprovalReceiverDto>>($"signature-approval-receivers/{approvalId}");
        }
    }
}
