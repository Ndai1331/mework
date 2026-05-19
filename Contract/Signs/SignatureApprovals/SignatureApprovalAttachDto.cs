namespace Contract.Signs.SignatureApprovals
{
    public class SignatureApprovalAttachDto
    {
        public Guid Id { get; set; }
        public Guid ApprovalId { get; set; }
        public string? FileName { get; set; }
        public string? Extentions { get; set; }
        public string? AbsolutePath { get; set; }
        public string? URL { get; set; }
    }
}
