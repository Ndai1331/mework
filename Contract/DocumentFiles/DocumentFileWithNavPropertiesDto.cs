using Contract.DocumentTypes;
using Contract.IssuingAgencys;
using Contract.SendingFiles;
using Core.Enum;
using Domain.DocumentFiles;
using Domain.IssuingAgencys;

namespace Contract.DocumentFiles
{
    public class DocumentFileWithNavPropertiesDto
    {
        public DocumentFileDto File { get; set; }
        public IssuingAgencyDto IssuingAgency { get; set; }
        public DocumentTypeDto DocumentType { get; set; }
        public SendingFileDto SendingFile { get; set; }
        public bool IsSentFile { get; set; } 
    }
}