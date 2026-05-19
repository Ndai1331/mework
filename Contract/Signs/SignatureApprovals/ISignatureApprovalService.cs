using Contract.Departments;

namespace Contract.Signs.SignatureApprovals
{
    public interface ISignatureApprovalService
    {
        Task<SignatureApprovalDto> CreateAsync(CreateUpdateSignatureApprovalDto input);
        Task<SignatureApprovalDto> UpdateAsync(CreateUpdateSignatureApprovalDto input, Guid id);
        Task DeleteAsync(Guid id);
        Task<ApiResponseBase<SignatureApprovalSearchResponseDto>> GetAllAsync(SignatureApprovalFilter filter);
        Task<SignatureApprovalDto> GetByIdAsync(Guid id);
        Task UpdateApprovalActionAsync(SignApprovalRequest request);
        Task CreatePdfFileAsync(Guid approvalId, Guid signerId);
        Task<List<DepartmentDto>> GetDepartmentsAsync(SignatureApprovalFilter filter);
        Task<ApiResponseBase<byte[]>> ExportExcel(SignatureApprovalFilter filters);
    }
}
