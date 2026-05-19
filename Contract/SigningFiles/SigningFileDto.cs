namespace Contract.SigningFiles
{
    public class SigningFileDto
    {
        public Guid Id { get; set; }
        public Guid SenderId { get; set; }
        public string? Name { get; set; }
        public string? SenderFullName { get; set; }
        public Guid ReceiverId { get; set; }
        public string? ReceiverFullName { get; set; }
        public Guid FileId { get; set; }
        public string? FileName { get; set; }
        public string? FileCode { get; set; }
        public DateTime SentDate { get; set; }
        public DateTime? SignedDate { get; set; }

        public string? FileUrl { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int Order { get; set; }
        public int PageNumberSign { get; set; }

        public bool DisableSign
        {
            get
            {
                var allow = false;

                if (this.Order == 1)
                {
                    allow =
                        (this.IsReceiverSign == null || !this.IsReceiverSign.Value)
                            ? false
                            : this.IsReceiverSign.Value;
                }
                else if (this.ListSign != null && this.ListSign.Count > 0)
                {
                    //  var previouseSign = this.ListSign.Where(x=>  [this.Order - 1];
                    var currentSign =
                        from val in this.ListSign
                        where val.Key == (this.Order)
                        select val;

                    var previouseSign =
                        from val in this.ListSign
                        where val.Key == (this.Order - 1)
                        select val;

                    if (
                        currentSign.First().Key != null
                        && currentSign.First().Value.HasValue
                        && currentSign.First().Value.Value
                    )
                    {
                        return true;
                    }
                    else if (previouseSign.First().Key != null)
                    {
                        bool? previouseValue = previouseSign.First().Value;
                        allow = previouseValue.HasValue && previouseValue.Value ? false : true;
                    }
                }

                return allow;
            }
        }

        public bool? IsReceiverSign { get; set; } = false;
        public List<KeyValuePair<int, bool?>> ListSign { get; set; }

        public Guid? FileFolderId { get; set; }
        public string? FileFolderName { get; set; }
        public Guid? IssuingAgencyId { get; set; }
        public string? IssuingAgencyName { get; set; }
        public Guid? FileTypeId { get; set; }
        public string? FileTypeName { get; set; }
    }
}
