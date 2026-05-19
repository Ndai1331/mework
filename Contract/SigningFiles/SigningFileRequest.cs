namespace Contract.SigningFiles
{
    public class SigningFileRequest
    {
        public Guid? Id { get; set; }
        public Guid Sender { get; set; }
        public Guid FileId { get; set; }
        public Guid ReceiverId { get; set; } = Guid.Empty;
        public int Order { get; set; } = 1;
        public string XValue { get; set; } = "0";
        public string YValue { get; set; } = "0";
        public int X { get; set; } = 0;
        public int Y { get; set; } = 0;
        public DateTime SentDate { get; set; }
        public int PageNumberSign { get; set; } = 1;
        public bool? IsReceiverSign { get; set; }
        public bool SignType { set; get; } = true;
    }

    public class UserSignRequest
    {
        public Guid FielId { get; set; }
        public Guid UserId { get; set; }
        public int Order { get; set; }
        public string Comment { set; get; } = string.Empty;
    }
}
