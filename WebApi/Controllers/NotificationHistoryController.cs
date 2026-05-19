using Application.NotificationHistories;
using Contract;
using Contract.NotificationHistories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/notification-histories/")]
    [Authorize]
    public class NotificationHistoryController
    {
        private readonly NotificationHistoryService _notificationHistoryService;

        public NotificationHistoryController(NotificationHistoryService notificationHistoryService)
        {
            _notificationHistoryService = notificationHistoryService;
        }

        [HttpPost]
        public async Task<ApiResponseBase<NotificationHistoryDto>> CreateAsync(CreateUpdateNotificationHistoryDto input)
        {
            return await _notificationHistoryService.CreateAsync(input);
        }


        [HttpPost]
        [Route("filter")]
        public async Task<ApiResponseBase<List<NotificationHistoryDto>>> GetListPagingAsync(NotificationHistoryFilterPagingDto filterPaging)
        {
            return await _notificationHistoryService.GetListPagingAsync(filterPaging);
        }

    }
}
