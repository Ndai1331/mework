namespace Contract.Signs.SignatureApprovals
{
    public interface ISignatureApprovalAttachService
    {
        Task<List<SignatureApprovalAttachDto>> GetListAsync(Guid approvalId);
    }
}
