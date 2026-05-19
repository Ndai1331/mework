using System.ComponentModel.DataAnnotations;

namespace Contract.TheKhachHang
{
    public class CustomerCardDto
    {
        public int Id { get; set; }
        public string No { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Value { get; set; } = 0;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public int? CompanyId { get; set; }
        public string? CodeCompany { get; set; }
        public string? NameCompany { get; set; }
        public string? CompanyContractNo { get; set; }
        public Guid? UserId { get; set; }
        public string? UserFullName { get; set; }
        public string? UserCode { get; set; }
        public int? CardTypeId { get; set; }
        public string? CardTypeNo { get; set; }
        public string? CardTypeName { get; set; }
        public string? Code { get; set; } = string.Empty;
        public decimal? Balance { get; set; } = 0;
        public DateTime? CardCreatedDate { get; set; }
        public DateTime? CardExpiredDate { get; set; }
    }

    public class CreateUpdateCustomerCardDto
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "Mã thẻ khách hàng không được để trống")]
        public string? No { get; set; }
        [Required(ErrorMessage = "Công ty không được để trống"), Range(1, int.MaxValue, ErrorMessage = "Công ty không được để trống")]
        public int? CompanyId { get; set; }
        [Required(ErrorMessage = "Loại thẻ không được để trống"), Range(1, int.MaxValue, ErrorMessage = "Loại thẻ không được để trống")]
        public int? CardTypeId { get; set; }
        [Required(ErrorMessage = "Người dùng không được để trống")]
        public Guid? UserId { get; set; }

        public decimal Value { get; set; } = 0;
        public decimal? Balance { get; set; } = 0;

        public DateTime? CardCreatedDate { get; set; }

        [Required(ErrorMessage = "Ngày hết hạn thẻ không được để trống")]
        public DateTime? CardExpiredDate { get; set; }
        public string? Code { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public Guid? UpdatedBy { get; set; }
        public Guid? CreatedBy { get; set; }
    }
}