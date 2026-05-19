using Contract;
using Contract.Departments;
using Contract.Signs.SignatureApprovals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.Signs.SignatureApprovals
{
    [ApiController]
    [Route("api/signature-approvals/")]
    [Authorize]
    public class SignatureApprovalController : ISignatureApprovalService
    {
        private readonly ISignatureApprovalService _signatureApprovalService;

        public SignatureApprovalController(ISignatureApprovalService signatureApprovalService)
        {
            _signatureApprovalService = signatureApprovalService ?? throw new ArgumentNullException(nameof(signatureApprovalService));
        }

        [HttpPost]
        public async Task<SignatureApprovalDto> CreateAsync(CreateUpdateSignatureApprovalDto input)
        {
            return await _signatureApprovalService.CreateAsync(input);
        }

        [HttpDelete("{id}")]
        public async Task DeleteAsync(Guid id)
        {
            await _signatureApprovalService.DeleteAsync(id);
        }

        [HttpGet("{id}")]
        public async Task<SignatureApprovalDto> GetByIdAsync(Guid id)
        {
            return await _signatureApprovalService.GetByIdAsync(id);
        }

        [HttpPut("{id}")]
        public async Task<SignatureApprovalDto> UpdateAsync(CreateUpdateSignatureApprovalDto input, Guid id)
        {
            return await _signatureApprovalService.UpdateAsync(input, id);
        }

        [HttpPost("search")]
        public async Task<Contract.ApiResponseBase<SignatureApprovalSearchResponseDto>> GetAllAsync(SignatureApprovalFilter filter)
        {
            return await _signatureApprovalService.GetAllAsync(filter);
        }

        [HttpPost("departments")]
        public async Task<List<DepartmentDto>> GetDepartmentsAsync(SignatureApprovalFilter filter)
        {
            return await _signatureApprovalService.GetDepartmentsAsync(filter);
        }

        [HttpPost("action")]
        public async Task UpdateApprovalActionAsync(SignApprovalRequest request)
        {
            await _signatureApprovalService.UpdateApprovalActionAsync(request);
        }

        [HttpGet("create-signature-file/{approvalId}/{signerId}")]
        public async Task CreatePdfFileAsync(Guid approvalId, Guid signerId)
        {
            await _signatureApprovalService.CreatePdfFileAsync(approvalId, signerId);
        }

        [HttpPost]
        [Route("export-excel")]
        public async Task<ApiResponseBase<byte[]>> ExportExcel(SignatureApprovalFilter filters)
        {
            return await _signatureApprovalService.ExportExcel(filters);
        }
    }
}
