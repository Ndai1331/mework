namespace Contract.Firebases
{
    public interface IFirebaseService
    {
        Task<ApiResponseBase<string>> PushNotificationAsync(PushNotificationDto request);
        Task<ApiResponseBase<string>> PushNotificationAsync1(PushNotificationDto request);
    }
}