using System.Net.Http.Headers;
using System.Text;
using Contract.Identity.UserManager;
using Core.Enum;
using Domain.NotificationsHistories;
using Google.Apis.Auth.OAuth2;
using Newtonsoft.Json;
using SqlServ4r.Helper.Models;
using SqlServ4r.Repository.AppConfigs;
using SqlServ4r.Repository.NotificationHistories;

namespace SqlServ4r.Helper
{
    public static class SendNotification
    {
        public static async Task<string> PushNotificationAsync(
            List<UserTokenDto> userTokenQuerys,
            string title,
            string content,
            string destinationCode,
            AppConfigRepository _appConfigRepository,
            NotificationHistoryRepository _notificationHistoryRepository
        )
        {
            string result = string.Empty;
            try
            {
                var config = await _appConfigRepository.FirstOrDefaultAsync(x => x.IsApply);
                if (
                    config is not null
                    && config.Firebase
                    && !string.IsNullOrEmpty(config.MessagingSenderId)
                    && !string.IsNullOrEmpty(config.ServerKey)
                )
                {
                    string bearertoken = string.Empty;
                    string scopes = "https://www.googleapis.com/auth/firebase.messaging";
                    string filename = Path.GetFileName("~/qlvb-a33d2-p91kn-dc1ab8f695.json");

                    using (var stream = new FileStream(filename, FileMode.Open, FileAccess.Read))
                    {
                        bearertoken = GoogleCredential
                            .FromStream(stream) // Loads key file
                            .CreateScoped(scopes) // Gathers scopes requested
                            .UnderlyingCredential // Gets the credentials
                            .GetAccessTokenForRequestAsync()
                            .Result; // Gets the Access Token
                    }

                    List<NotificationHistory> listNotification = new List<NotificationHistory>();
                    Root rootObj = new Root();
                    rootObj.message = new Message();
                    rootObj.message.notification = new Notification();
                    rootObj.message.data = new Data();
                    rootObj.message.notification.title = title;
                    rootObj.message.notification.body = content;
                    rootObj.message.apns = new APNS();
                    rootObj.message.apns.payload = new APNSPayload();
                    rootObj.message.apns.payload.aps = new APNSPayloadAPS();
                    rootObj.message.apns.payload.aps.sound = "default";
                    rootObj.message.data.destinationCode = destinationCode;
                    rootObj.message.data.priority = "high";
                    rootObj.message.data.title = title;
                    rootObj.message.data.sound = "default";
                    foreach (var user in userTokenQuerys)
                    {
                        rootObj.message.token = user.Value; //FCM Token id

                        listNotification.Add(
                            new NotificationHistory()
                            {
                                UserId = user.UserId,
                                Status = false,
                                SendDate = DateTime.UtcNow,
                                Title = title,
                                Content = content,
                                Type = NotificationType.Unknown,
                                PushNotificationType = null,

                            }
                        );
                        using (var client = new HttpClient())
                        {
                            client.BaseAddress = new Uri(
                                "https://fcm.googleapis.com/v1/projects/hospital-d8ced/messages:send"
                            );
                            client.DefaultRequestHeaders.Accept.Add(
                                new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(
                                    "application/json"
                                )
                            );
                            client.DefaultRequestHeaders.TryAddWithoutValidation(
                                "Authorization",
                                $"Bearer {bearertoken}"
                            );

                            string jsonObj = JsonConvert.SerializeObject(
                                rootObj,
                                Formatting.Indented
                            );

                            var data = new StringContent(
                                jsonObj,
                                Encoding.UTF8,
                                "application/json"
                            );
                            data.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                            var response = await client.PostAsync("", data); // Calling The FCM httpv1 API
                            var jsonResponse = await response.Content.ReadAsStringAsync();
                            var responseObj = JsonConvert.DeserializeObject(jsonResponse);
                        }
                    }

                    await _notificationHistoryRepository.AddRangeAsync(listNotification);
                }
                else
                    result = "Config firebase not apply or serverkey, sender id is null";

                return result;
            }
            catch (Exception ex)
            {
                result = ex.Message;
                return result;
            }
        }
    }
}
