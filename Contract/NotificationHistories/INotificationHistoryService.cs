using Domain.NotificationsHistories;
using System.Linq.Expressions;

namespace Contract.NotificationHistories
{
    public interface INotificationHistoryService
    {
        Task<ApiResponseBase<NotificationHistoryDto>> CreateAsync(CreateUpdateNotificationHistoryDto input);
        Task<ApiResponseBase<List<NotificationHistoryDto>>> GetListPagingAsync(NotificationHistoryFilterPagingDto filterPaging);
    }
}
