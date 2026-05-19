using Domain.DocumentTypes;
using Domain.IssuingAgencys;
using Domain.SendingFiles;

namespace Domain.DocumentFiles
{
    public class DocumentFileWithNavProperties
    {
        public DocumentFile File { get; set; }
        
        public IssuingAgency IssuingAgency { get; set; }
        
        public DocumentType DocumentType { get; set; }
        
        public SendingFile SendingFile { get; set; }
        public bool IsSentFile { get; set; } = false;
    }
}