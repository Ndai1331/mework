using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Companies;
using Domain.Identity.Users;

namespace Domain.TheKhacHang
{
    public class CustomerCardPayment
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

        public int? CustomerCardId { get; set; }
        [ForeignKey("CustomerCardId")]
        public virtual CustomerCard? CustomerCard { get; set; }
        [MaxLength(20)]
        public string PaymentNo { get; set; } = string.Empty;

        [MaxLength(20)]
        public string InvoiceNo { get; set; } = string.Empty;
        public DateTime PaymentDate { get; set; }
        public decimal PaymentAmount { get; set; } = 0;
        public decimal CardBalanceAmount { get; set; } = 0;
        public decimal AmountPresent { get; set; } = 0;

        [MaxLength(150)]
        public string CashierName { get; set; } = string.Empty;

        [MaxLength(250)]
        public string Description { get; set; } = string.Empty;
        [MaxLength(255)]
        public string AttachFile { get; set; } = string.Empty;
        public bool IsDeleted { get; set; } = false;

        public virtual ICollection<AttachFile>? AttachFiles { get; set; }
    }
}