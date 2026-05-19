using System.ComponentModel.DataAnnotations;

namespace Contract.TheKhachHang
{
    public class CustomerCardDepositDto
    {
        public int Id { get; set; }
        public string InvoiceNo { get; set; } = string.Empty;
        public int? CustomerCardId { get; set; }
        public string? CustomerCardNo { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public DateTime DepositDate { get; set; }
        public decimal DepositAmount { get; set; } = 0;
        public decimal AmountPresent { get; set; } = 0;
        public string DepositName { get; set; } = string.Empty;
        public string CashierName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsDeleted { get; set; } = false;
        public int? AttachFileId { get; set; }
        public Dictionary<string, string>? AttachFiles { get; set; }

    }

    public class CreateUpdateCustomerCardDepositDto
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "Số thẻ khách hàng không được để trống")]
        public int? CustomerCardId { get; set; }
        [Required(ErrorMessage = "Số hóa đơn không được để trống")]
        public string? InvoiceNo { get; set; }
        public DateTime? InvoiceDate { get; set; }

        [Required(ErrorMessage = "Ngày nộp tiền không được để trống")]
        public DateTime DepositDate { get; set; }

        [Required(ErrorMessage = "Số tiền nộp không được để trống"), Range(1, double.MaxValue, ErrorMessage = "Số tiền nộp phải lớn hơn 1")]
        public decimal DepositAmount { get; set; } = 0;
        public decimal AmountPresent { get; set; } = 0;
        public decimal CardValue { get; set; } = 0;
        public string DepositName { get; set; } = string.Empty;
        public string CashierName { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public int? AttachFileId { get; set; }
        public Dictionary<string, string>? AttachFiles { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
    }
}