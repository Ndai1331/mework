using System.Text.Json.Serialization;
using Contract.Base;
using Core.Enum;

namespace Contract.SigningFiles
{
    public class SignFileFilterPagingDto : BaseFilterPagingDto
    {
        public Guid? UserId { get; set; }
        public Guid? IssuingAgencyId { get; set; }
        public Guid? DocumentFolderId { get; set; }
        public Guid? FileTypeId { get; set; }
        public bool? IsSigned { get; set; }

        public string? Text { get; set; }
        public DateTime? StartDay { get; set; }
        public DateTime? EndDay { get; set; }
    }
}
