namespace Contract.Signs.SignatureApprovals
{
    public interface ISignatureApprovalSignerService
    {
        Task<List<SignatureApprovalSignerDto>> GetListAsync(Guid approvalId);
    }
}
