using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Enum;
using Domain.AppConfigs;
using Domain.AppointmentPayments;
using Domain.AppointmentServices;
using Domain.Identity.Users;

namespace Domain.TheKhacHang
{
    public class CardType
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime ModifiedDate { get; set; } = DateTime.Now;


        public Guid? CreatedBy { get; set; }
        [ForeignKey("CreatedBy")]
        public User? CreatedUser { get; set; }
        public Guid? ModifiedBy { get; set; }
        [ForeignKey("ModifiedBy")]
        public User? ModifiedUser { get; set; }
        public string No { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Value { get; set; } = 0;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;

        public virtual ICollection<CustomerCard>? CustomerCards { get; set; }
    }
}