using Domain.TheKhacHang;
using System.Linq.Expressions;

namespace Contract.TheKhachHang
{
    public interface ICustomerCardPaymentService
    {
        Task<ApiResponseBase<CustomerCardPaymentDto>> CreateAsync(CreateUpdateCustomerCardPaymentDto input);
        Task<ApiResponseBase<CustomerCardPaymentDto>> UpdateAsync(CreateUpdateCustomerCardPaymentDto input, int id);
        Task DeleteAsync(int id);
        Task<ApiResponseBase<SearchResponseDto<CustomerCardPaymentDto>>> GetListAsync(BaseFilterPagingDto filter);
        Task<ApiResponseBase<byte[]>> ExportExcel(FilterByDateTimeDto filter);
    }
}