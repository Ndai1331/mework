namespace Contract.Signs.SignatureApprovals
{
    public class CreateUpdateApprovalDiscussionDto
    {
        public Guid ApprovalId { get; set; }
        public Guid UserId { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime CommentDate { get; set; }
    }
}
