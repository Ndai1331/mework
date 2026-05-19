namespace Contract.Signs.SignatureApprovals
{
    public interface ISignatureApprovalReceiverService
    {
        Task<List<SignatureApprovalReceiverDto>> GetListAsync(Guid approvalId);
    }
}
