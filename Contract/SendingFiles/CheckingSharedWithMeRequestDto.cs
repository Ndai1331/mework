using System;

namespace Contract.SendingFiles
{
    public class CheckingSharedWithMeRequestDto
    {
        public Guid  UserID { get; set; }
        public Guid  FileID { get; set; }
    }
}