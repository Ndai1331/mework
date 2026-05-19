using Core.Enum;

namespace Contract
{
    public class BaseFilterPagingDto
    {
        public string? FilterText { get; set; }
        public string? Title { get; set; }
        public string? PostCategoryName { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? No { get; set; }
        public string? Code { get; set; }
        public string? UserFullName { get; set; }
        public string? CompanyName { get; set; }
        public string? InvoiceNo { get; set; }
        public string? CustomerCardNo { get; set; }
        public string? DepositName { get; set; }
        public string? UserCode { get; set; }
        public string? CashierName { get; set; }
        public int? IntId { get; set; }
        public bool? IsActive { get; set; }
        public Guid? GuidId { get; set; }
        public Guid? DoctorId { get; set; }
        public Guid? PatientId { get; set; }
        public int Skip { get; set; } = 0;
        public int Take { get; set; } = 10;
        public string? Sort { set; get; }
        public BookingAppointmentStatusType? BookingStatus { get; set; }
        public PaymentStatusType? PaymentStatus { get; set; }

        public DateTime FromDate { get; set; } = DateTime.Now.AddDays(-30);
        public DateTime ToDate { get; set; } = DateTime.Now;
    }

    public class BaseFilterByDateTimeDto : BaseFilterPagingDto
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }


    public class FilterByDateTimeDto
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
}
