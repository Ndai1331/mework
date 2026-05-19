using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Contract;
using Contract.QuickBookings;
using WebClient.RequestHttp;

namespace WebClient.Service.QuickBookings
{
    public class QuickBookingService : IQuickBookingService
    {
        public async Task<List<QuickBookingDto>> GetListAsync(BaseFilterByDateTimeDto input)
        {
            return await RequestClient.PostAPIAsync<List<QuickBookingDto>>("quick-booking/list", input);
        }
        public async Task<QuickBookingDto> GetByIdAsync(Guid id)
        {
            return await RequestClient.GetAPIAsync<QuickBookingDto>($"quick-booking/{id}");
        }

        public async Task<QuickBookingDto> CreateAsync(QuickBookingDto input)
        {
            return await RequestClient.PostAPIAsync<QuickBookingDto>("quick-booking",input);
        }

        public async  Task<QuickBookingDto> UpdateAsync(QuickBookingDto input, Guid id)
        {
            return await RequestClient.PutAPIAsync<QuickBookingDto>($"quick-booking/{id}",input);
        }

        public async Task DeleteAsync(Guid id)
        {
            await RequestClient.DeleteAPIAsync<Task>($"quick-booking/{id}");
        }


        public async Task<ApiResponseBase<byte[]>> ExportExcel(BaseFilterByDateTimeDto filters)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<byte[]>>("quick-booking/export-excel", filters);
        }
    }
}