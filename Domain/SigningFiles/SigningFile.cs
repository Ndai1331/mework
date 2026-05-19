using Domain.DocumentFiles;
using Domain.Identity.Users;

namespace Domain.SigningFiles
{
    public class SigningFile
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        //id-user
        public Guid SenderId { get; set; }
        public Guid ReceiverId { get; set; }
        public Guid FileId { get; set; }
        public DateTime SentDate { get; set; }
        public DateTime? SignedDate { get; set; }
        public int Order { get; set; }
        public int X { get; set; } = 0;
        public int Y { get; set; } = 0;

        public string? FileUrl { get; set; }
        public int PageNumberSign { get; set; } = 1;
        public bool? IsReceiverSign { get; set; }
        public bool? SignType { get; set; } = true; // true là electronic, false là digital
        //navaigation
        public User ReceiverUser { get; set; }
        public User SenderUser { get; set; }
        public DocumentFile DocumentFile { get; set; }
    }
}
