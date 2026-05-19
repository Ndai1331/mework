using System;
using Domain.DocumentFiles;
using Domain.DocumentTypes;
using Domain.IssuingAgencys;
using Domain.SendingFiles;
using Domain.SigningFiles;

namespace Domain.MyFiles
{
    public class MyFileWithNavProperties
    {
        public Guid Id { set; get; }
        public bool IsReceiverSign { set; get; } = false;
        public DocumentFile File { get; set; }
        public DocumentType DocumentType { get; set; }
        public List<SendingFile> SendingFiles { get; set; }
        public List<SigningFile> SigningFiles { get; set; }
        public IssuingAgency IssuingAgency { get; set; }
    }
}
