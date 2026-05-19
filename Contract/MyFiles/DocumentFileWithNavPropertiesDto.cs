using Contract.DocumentFiles;
using Contract.DocumentTypes;
using Contract.IssuingAgencys;
using Contract.SendingFiles;
using Contract.SigningFiles;

namespace Contract.MyFiles
{
    public class MyFileWithNavPropertiesDto
    {
        public Guid Id { set; get; }
        public bool IsReceiverSign { set; get; } = false;
        public DocumentFileDto File { get; set; }
        public IssuingAgencyDto IssuingAgency { get; set; }
        public DocumentTypeDto DocumentType { get; set; }
        public SendingFileDto SendingFile { get; set; }
        public List<SigningFileDto> SigningFiles { get; set; }
    }
}
