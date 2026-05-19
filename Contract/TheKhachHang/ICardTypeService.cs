using Domain.TheKhacHang;
using System.Linq.Expressions;

namespace Contract.TheKhachHang
{
    public interface ICardTypeService
    {
        Task<CardTypeDto> CreateAsync(CreateUpdateCardTypeDto input);
        Task<CardTypeDto> UpdateAsync(CreateUpdateCardTypeDto input, int id);
        Task DeleteAsync(int id);
        Task<ApiResponseBase<SearchResponseDto<CardTypeDto>>> GetListAsync(BaseFilterPagingDto filter);
    }
}