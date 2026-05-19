using Domain.TheKhacHang;
using System.Linq.Expressions;

namespace Contract.TheKhachHang
{
    public interface ICustomerCardService
    {
        Task<ApiResponseBase<CustomerCardDto>> CreateAsync(CreateUpdateCustomerCardDto input);
        Task<ApiResponseBase<CustomerCardDto>> CheckExistByUserAsync(Guid userId);
        Task<ApiResponseBase<CustomerCardDto>> UpdateAsync(CreateUpdateCustomerCardDto input, int id);
        Task DeleteAsync(int id);
        Task<ApiResponseBase<SearchResponseDto<CustomerCardDto>>> GetListAsync(BaseFilterPagingDto filter);
    }
}