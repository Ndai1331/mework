using Contract;
using Contract.Signs.SignatureApprovals;
using Contract.Specialties;
using Syncfusion.Blazor.Inputs;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebClient.RequestHttp;

namespace WebClient.Service.Signs.SignatureApprovals
{
    public class SignatureApprovalSignerService : ISignatureApprovalSignerService
    {
        public async Task<List<SignatureApprovalSignerDto>> GetListAsync(Guid approvalId)
        {
            return await RequestClient.GetAPIAsync<List<SignatureApprovalSignerDto>>($"signature-approval-signers/{approvalId}");
        }
    }
}
