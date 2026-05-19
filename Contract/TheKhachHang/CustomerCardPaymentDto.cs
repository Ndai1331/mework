using System.ComponentModel.DataAnnotations;

namespace Contract.TheKhachHang
{
    public class CustomerCardPaymentDto
    {
        public int Id { get; set; }
        public string No { get; set; } = string.Empty;
        public string InvoiceNo { get; set; } = string.Empty;
        public int? CustomerCardId { get; set; }
        public string? CustomerCardNo { get; set; }
        public string? CompanyContractNo { get; set; }
        public string? UserFullName { get; set; }
        public string? CompanyName { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal PaymentAmount { get; set; } = 0;
        public decimal CardBalanceAmount { get; set; } = 0;
        public decimal AmountPresent { get; set; } = 0;
        public string CashierName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Dictionary<string, string>? AttachFiles { get; set; }
    }

    public class CreateUpdateCustomerCardPaymentDto
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "Số thẻ khách hàng không được để trống")]
        public int? CustomerCardId { get; set; }
        public string? InvoiceNo { get; set; }
        [Required(ErrorMessage = "Ngày thanh toán không được để trống")]
        public DateTime PaymentDate { get; set; }
        [Required(ErrorMessage = "Số tiền thanh toán không được để trống"), Range(1, double.MaxValue, ErrorMessage = "Số tiền thanh toán phải lớn hơn 1")]
        public decimal PaymentAmount { get; set; } = 0;
        public decimal CardBalanceAmount { get; set; } = 0;
        public decimal AmountPresent { get; set; } = 0;
        public string CashierName { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public Dictionary<string, string>? AttachFiles { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public bool IsActive { get; set; } = true;



        public string? CompanyContractNo { get; set; }
        public string? CompanyName { get; set; }
    }
}