using Domain.TheKhacHang;
using System.Linq.Expressions;

namespace Contract.TheKhachHang
{
    public interface ICustomerCardDepositService
    {
        Task<ApiResponseBase<CustomerCardDepositDto>> CreateAsync(CreateUpdateCustomerCardDepositDto input);
        Task<ApiResponseBase<CustomerCardDepositDto>> UpdateAsync(CreateUpdateCustomerCardDepositDto input, int id);
        Task DeleteAsync(int id);
        Task<ApiResponseBase<SearchResponseDto<CustomerCardDepositDto>>> GetListAsync(BaseFilterPagingDto filter);
    }
}