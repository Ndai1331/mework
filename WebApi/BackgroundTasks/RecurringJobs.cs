
using Contract.PushNotifications;
using Hangfire;
namespace WebApi.BackgroundTasks
{
    public static class BackgroundTasks
    {
        public static void GetJobs()
        {
            RecurringJob.AddOrUpdate<IPushNotificationService>("push-notification-function", 
                g => g.ExecutePushNotification(), "*/30 * * * * *");
        }
    }
}

