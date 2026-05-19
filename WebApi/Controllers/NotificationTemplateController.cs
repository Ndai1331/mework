using Application.NotificationTemplates;
using Contract;
using Contract.NotificationTemplates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/notification-templates/")]
    [Authorize]
    public class NotificationTemplateController
    {
        private readonly NotificationTemplateService _notificationTemplateService;

        public NotificationTemplateController(NotificationTemplateService notificationTemplateService)
        {
            _notificationTemplateService = notificationTemplateService;
        }

        [HttpPost]
        public async Task<ApiResponseBase<NotificationTemplateDto>> CreateAsync(CreateUpdateNotificationTemplateDto input)
        {
            return await _notificationTemplateService.CreateAsync(input);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<ApiResponseBase<NotificationTemplateDto>> DeleteAsync(Guid id)
        {
            return await _notificationTemplateService.DeleteAsync(id);
        }

        [HttpGet]
        public async Task<ApiResponseBase<List<NotificationTemplateDto>>> GetListAsync()
        {
            return await _notificationTemplateService.GetListAsync();
        }


        [HttpPost]
        [Route("filter")]
        public async Task<ApiResponseBase<List<NotificationTemplateDto>>> GetListPagingAsync(NotificationTemplateFilterPagingDto filterPaging)
        {
            return await _notificationTemplateService.GetListPagingAsync(filterPaging);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<ApiResponseBase<NotificationTemplateDto>> UpdateAsync(CreateUpdateNotificationTemplateDto input, Guid id)
        {
            return await _notificationTemplateService.UpdateAsync(input, id);
        }
    }
}
