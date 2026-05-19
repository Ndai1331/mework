using Contract;
using Contract.Firebases;
using WebClient.RequestHttp;

namespace WebClient.Service.Firebases
{
    public class FirebaseService : IFirebaseService
    {
        public FirebaseService()
        {
            
        }
       
        public async Task<ApiResponseBase<string>> PushNotificationAsync(PushNotificationDto input)
        {
             return await RequestClient.PostAPIAsync<ApiResponseBase<string>>("firebases", input);
        }

        public Task<ApiResponseBase<string>> PushNotificationAsync1(PushNotificationDto request)
        {
            throw new NotImplementedException();
        }
    }
}