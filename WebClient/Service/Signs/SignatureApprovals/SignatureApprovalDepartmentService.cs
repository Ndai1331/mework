using Contract;
using Contract.Signs.SignatureApprovals;
using Contract.Specialties;
using Syncfusion.Blazor.Inputs;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebClient.RequestHttp;

namespace WebClient.Service.Signs.SignatureApprovals
{
    public class SignatureApprovalDepartmentService : ISignatureApprovalDepartmentService
    {
        public async Task<List<SignatureApprovalDepartmentDto>> GetListAsync(Guid approvalId)
        {
            return await RequestClient.GetAPIAsync<List<SignatureApprovalDepartmentDto>>($"signature-approval-departments/{approvalId}");
        }
    }
}
