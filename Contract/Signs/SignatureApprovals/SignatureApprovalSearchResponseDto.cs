namespace Contract.Signs.SignatureApprovals
{
    public class SignatureApprovalSearchResponseDto
    {
        public int TotalItem { set; get; } = 0;
        public List<SignatureApprovalDto> Result { set; get; } = new List<SignatureApprovalDto>();
    }
}
