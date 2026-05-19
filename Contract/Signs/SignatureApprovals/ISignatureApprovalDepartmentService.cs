namespace Contract.Signs.SignatureApprovals
{
    public interface ISignatureApprovalDepartmentService
    {
        Task<List<SignatureApprovalDepartmentDto>> GetListAsync(Guid approvalId);
    }
}
