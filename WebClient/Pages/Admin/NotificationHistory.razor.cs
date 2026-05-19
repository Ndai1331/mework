using Contract.NotificationHistories;
using Contract.Notifications;
using Core.Enum;

namespace WebClient.Pages.Admin
{
    public partial class NotificationHistory
    {
        public string HeaderTitle = "Notification Histories";
        public List<NotificationHistoryDto> NotificationHistories { get; set; } = new List<NotificationHistoryDto>();

        public NotificationHistoryFilterPagingDto Filter { get; set; } = new NotificationHistoryFilterPagingDto();
 

        protected override void OnInitialized()
        {
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                HeaderTitle = L["NotificationHistories"];
                await InvokeAsync(async () =>
                {
                    await GetNotificationHistories();
                    StateHasChanged();
                },ActionType.LoadData);
            }
        }

        public async Task GetNotificationHistories()
        {
            var result  = await _notificationHistoryService.GetListPagingAsync(Filter);
            if (result.IsSuccess)
            {
                NotificationHistories = result.Data;
            }
        }
    }
}