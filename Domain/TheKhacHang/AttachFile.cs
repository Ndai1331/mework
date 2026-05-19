using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Enum;
using Domain.Companies;
using Domain.Identity.Users;

namespace Domain.TheKhacHang
{
    public class AttachFile
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime ModifiedDate { get; set; } = DateTime.Now;
        [ForeignKey("CreatedBy")]
        public Guid? CreatedBy { get; set; }
        public User? CreatedUser { get; set; }
        [ForeignKey("ModifiedBy")]
        public Guid? ModifiedBy { get; set; }
        public User? ModifiedUser { get; set; }


        public TheKHAttachFileType AttachFileType { get; set; } = TheKHAttachFileType.Payment;
        public int? CardDepositId { get; set; }
        [ForeignKey("CardDepositId")]
        public virtual CustomerCardDeposit? CustomerCardDeposit { get; set; }

        public int? CardPaymentId { get; set; }
        [ForeignKey("CardPaymentId")]
        public virtual CustomerCardPayment? CustomerCardPayment { get; set; }

        [MaxLength(250)]
        public string AttachFileName { get; set; } = string.Empty;
        public string File { get; set; } = string.Empty;
        public bool IsDeleted { get; set; } = false;
    }
}