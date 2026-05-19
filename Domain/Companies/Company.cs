using Domain.Identity.Users;
using Domain.TheKhacHang;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Companies
{
    public class Company
    {
        public Company()
        {
            ODX = 0;
        }
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public DateTime CreationDate { get; set; } = DateTime.Now;
        public Guid? CreatedBy { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string? ContractNo { get; set; } = string.Empty;
        public DateTime? ContractDate { get; set; }
        public string? Address { get; set; } = string.Empty;
        public string? Tel { get; set; } = string.Empty;
        public bool? IsActive { get; set; } = true;
        public int ODX { get; set; }
        public List<User>? Users { get; set; }
        public virtual List<CustomerCard>? CustomerCards { get; set; }
    }
}