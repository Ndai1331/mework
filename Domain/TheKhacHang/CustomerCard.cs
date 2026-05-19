using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Companies;
using Domain.Identity.Users;

namespace Domain.TheKhacHang
{
    public class CustomerCard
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

        public int? CompanyId { get; set; }
        [ForeignKey("CompanyId")]
        public virtual Company? Company { get; set; }

        public int? CardTypeId { get; set; }
        [ForeignKey("CardTypeId")]
        public virtual CardType? CardType { get; set; }


        public Guid? UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }


        [MaxLength(20)]
        public string No { get; set; } = string.Empty;
        [MaxLength(250)]
        public string Code { get; set; } = string.Empty;
        [MaxLength(250)]
        public string Description { get; set; } = string.Empty;
        public decimal Value { get; set; } = 0;
        public decimal? Balance { get; set; } = 0;
        public DateTime? CardCreatedDate { get; set; }
        public DateTime? CardExpiredDate { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;

        public virtual ICollection<CustomerCardDeposit>? CustomerCardDeposits { get; set; }
        public virtual ICollection<CustomerCardPayment>? CustomerCardPayments { get; set; }
    }
}