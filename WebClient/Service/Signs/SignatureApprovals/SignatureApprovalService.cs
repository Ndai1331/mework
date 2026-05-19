using Contract;
using Contract.Departments;
using Contract.Signs.SignatureApprovals;
using Contract.Specialties;
using Syncfusion.Blazor.Inputs;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebClient.RequestHttp;

namespace WebClient.Service.Signs.SignatureApprovals
{
    public class SignatureApprovalService : ISignatureApprovalService
    {
        public async Task<SignatureApprovalDto> CreateAsync(CreateUpdateSignatureApprovalDto input)
        {
            return await RequestClient.PostAPIAsync<SignatureApprovalDto>($"signature-approvals", input);
        }

        public async Task CreatePdfFileAsync(Guid approvalId, Guid signerId)
        {
            await RequestClient.GetAPIAsync<SignatureApprovalDto>($"signature-approvals/create-signature-file/{approvalId}/{signerId}");
        }

        public async Task DeleteAsync(Guid id)
        {
            await RequestClient.DeleteAPIAsync<SignatureApprovalDto>($"signature-approvals/{id}");
        }

        public async Task<ApiResponseBase<SignatureApprovalSearchResponseDto>> GetAllAsync(SignatureApprovalFilter filter)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<SignatureApprovalSearchResponseDto>>($"signature-approvals/search", filter);
        }

        public async Task<List<DepartmentDto>> GetDepartmentsAsync(SignatureApprovalFilter filter)
        {
            return await RequestClient.PostAPIAsync<List<DepartmentDto>>($"signature-approvals/departments", filter);
        }

        public async Task<SignatureApprovalDto> GetByIdAsync(Guid id)
        {
            return await RequestClient.GetAPIAsync<SignatureApprovalDto>($"signature-approvals/{id}");
        }

        public async Task UpdateApprovalActionAsync(SignApprovalRequest request)
        {
            await RequestClient.PostAPIAsync<SignatureApprovalDto>($"signature-approvals/action", request);
        }

        public async Task<SignatureApprovalDto> UpdateAsync(CreateUpdateSignatureApprovalDto input, Guid id)
        {
            return await RequestClient.PutAPIAsync<SignatureApprovalDto>($"signature-approvals/{id}", input);
        }
        public async Task<ApiResponseBase<byte[]>> ExportExcel(SignatureApprovalFilter filters)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<byte[]>>("signature-approvals/export-excel", filters);
        }
    }
}
