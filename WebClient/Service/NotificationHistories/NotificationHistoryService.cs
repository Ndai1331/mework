using Contract;
using Contract.NotificationHistories;
using WebClient.RequestHttp;

namespace WebClient.Service.NotificationHistories
{
    public class NotificationHistoryService : INotificationHistoryService
    {
        public async Task<ApiResponseBase<NotificationHistoryDto>> CreateAsync(CreateUpdateNotificationHistoryDto input)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<NotificationHistoryDto>>("notification-histories", input);
        }

        public async Task<ApiResponseBase<List<NotificationHistoryDto>>> GetListPagingAsync(NotificationHistoryFilterPagingDto filterPaging)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<List<NotificationHistoryDto>>>("notification-histories/filter", filterPaging);
        }

    }
}
