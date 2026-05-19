using Contract.Base;

namespace Contract.MyFiles
{
    public class MyFileFilter : FilterBase
    {
        public bool? IsReceiverSign { set; get; }
        public bool? IsSentSign { set; get; }

        public Guid? DocumentFolderId { get; set; }
        public Guid? IssuingAgencyId { get; set; }
        public Guid? FileTypeId { get; set; }
        public Guid? UserId { get; set;}
    }
}