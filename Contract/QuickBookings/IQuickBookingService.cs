using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Contract.QuickBookings;

namespace Contract.QuickBookings
{
    public interface IQuickBookingService
    {
        Task<List<QuickBookingDto>> GetListAsync(BaseFilterByDateTimeDto input);
        Task<QuickBookingDto> CreateAsync(QuickBookingDto input);
        Task<QuickBookingDto> UpdateAsync(QuickBookingDto input,Guid id);
        Task DeleteAsync(Guid id);
        Task<QuickBookingDto> GetByIdAsync(Guid id);
        Task<ApiResponseBase<byte[]>> ExportExcel(BaseFilterByDateTimeDto filters);
    }
}