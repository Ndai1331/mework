namespace Contract.Signs.SignatureApprovals
{
    public class ApprovalDiscussionDto
    {
        public Guid Id { get; set; }
        public Guid ApprovalId { get; set; }
        public Guid UserId { get; set; }
        public string Fullname { get; set; } = string.Empty;
        public string Comment { get; set; } = string.Empty;
        public DateTime CommentDate { get; set; }
        public bool IsDelete { get; set; }
    }
}
