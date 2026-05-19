using System.ComponentModel.DataAnnotations;
using Core.Enum;

namespace Contract.TheKhachHang
{
    public class AttachFileDto
    {
        public int Id { get; set; }
        public TheKHAttachFileType AttachFileType { get; set; } = TheKHAttachFileType.Payment;
        public int? CustomerCardPaymentId { get; set; }
        public int? CustomerCardDepositId { get; set; }
        public string? AttachFileName { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public string File { get; set; } = string.Empty;
        public bool IsDeleted { get; set; } = false;
    }

    public class CreateUpdateAttachFileDto
    {
        [Required(ErrorMessage = "Loại file không được để trống")]
        public TheKHAttachFileType AttachFileType { get; set; }
        public int? CustomerCardDepositId { get; set; }
        public int? CustomerCardPaymentId { get; set; }
        public string? AttachFileName { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public string File { get; set; } = string.Empty;
        public bool IsDeleted { get; set; } = false;
    }
}