namespace Contract.Signs.SignatureApprovals
{
    public interface IApprovalDiscussionService
    {
        Task<List<ApprovalDiscussionDto>> GetListAsync(Guid approvalId);
        Task<ApprovalDiscussionDto> CreateAsync(CreateUpdateApprovalDiscussionDto input);
        Task<ApprovalDiscussionDto> UpdateAsync(CreateUpdateApprovalDiscussionDto input, Guid id);
        Task DeleteAsync(Guid id);
    }
}
