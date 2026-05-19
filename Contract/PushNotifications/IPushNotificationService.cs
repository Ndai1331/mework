
namespace Contract.PushNotifications
{
	public interface IPushNotificationService
	{
        Task<bool> CreateAsync(TablePushNotificationDto input);
        void ExecutePushNotification();
    }
}

