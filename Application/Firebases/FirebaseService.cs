using System.Net.Http.Headers;
using System.Text;
using Application.Firebases.Models;
using Application.PushNotificationServices;
using Contract;
using Contract.Firebases;
using Contract.Identity.UserManager;
using Contract.PushNotifications;
using Core.Const;
using Core.Enum;
using Domain.Identity.Users;
using Domain.NotificationsHistories;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using SqlServ4r.Repository.AppConfigs;
using SqlServ4r.Repository.NotificationHistories;
using SqlServ4r.Repository.Notifications;
using SqlServ4r.Repository.NotificationTemplates;
using SqlServ4r.Repository.UserRoles;
using SqlServ4r.Repository.Users;
using SqlServ4r.Repository.UserTokens;
using Volo.Abp.DependencyInjection;


namespace Application.Firebases
{
    public class FirebaseService : ServiceBase, IFirebaseService, ITransientDependency
    {
        private readonly UserRepository _userRepository;
        private readonly UserTokenRepository _userTokenRepository;
        private readonly UserRoleRepository _userRoleRepository;
        private readonly NotificationHistoryRepository _notificationHistoryRepository;
        private readonly AppConfigRepository _appConfigRepository;
        private readonly PushNotificationService _pushNotificationService;


        public FirebaseService(
            UserRepository userRepository,
            UserTokenRepository userTokenRepository,
            UserRoleRepository userRoleRepository,
            NotificationRepository notificationRepository,
            NotificationTemplateRepository notificationTemplateRepository,
            NotificationHistoryRepository notificationHistoryRepository,
            AppConfigRepository appConfigRepository,
            PushNotificationService pushNotificationService
            )
        {
            _userRepository = userRepository;
            _userTokenRepository = userTokenRepository;
            _userRoleRepository = userRoleRepository;
            _notificationHistoryRepository = notificationHistoryRepository;
            _appConfigRepository = appConfigRepository;
            _pushNotificationService = pushNotificationService;
        }
        public async Task<ApiResponseBase<string>> PushNotificationAsync(PushNotificationDto request)
        {
            ApiResponseBase<string> result = new ApiResponseBase<string>();
            try
            {
                //var config = await _appConfigRepository.FirstOrDefaultAsync(x => x.IsApply);
                //if (config is not null && config.Firebase && !string.IsNullOrEmpty(config.MessagingSenderId) && !string.IsNullOrEmpty(config.ServerKey))
                //{

                //    List<UserTokenDto> userTokenQuery = new List<UserTokenDto>();
                //    if (request.FilterUser != null)
                //    {
                //        userTokenQuery = await (
                //                       from u in _userRepository.GetQueryable().Where(x => !x.IsDelete && x.IsActive)
                //                       join u_r in _userRoleRepository.GetQueryable() on u.Id equals u_r.UserId into u_rs
                //                       from urss in u_rs.DefaultIfEmpty()

                //                       join ut in _userTokenRepository.GetQueryable()
                //                       on u.Id equals ut.UserId into u_t
                //                       from u_ts in u_t.DefaultIfEmpty()

                //                       where (request.FilterUser.ProvinceId.HasValue ? u.ProvinceId == request.FilterUser.ProvinceId : 1 == 1)
                //                        && (request.FilterUser.DistrictId.HasValue ? u.DistrictId == request.FilterUser.DistrictId : 1 == 1)
                //                        && (request.FilterUser.Gender.HasValue ? u.Gender == request.FilterUser.Gender : 1 == 1)
                //                        && (request.FilterUser.RoleIds != null && request.FilterUser.RoleIds.Count > 0 ? request.FilterUser.RoleIds.Any(r => r == urss.RoleId) : 1 == 1)
                //                        && (request.FilterUser.Phones != null && request.FilterUser.Phones.Count > 0 ? request.FilterUser.Phones.Any(r => r == u.PhoneNumber) : 1 == 1)
                //                        && (request.FilterUser.DobFrom.HasValue ? u.DOB >= request.FilterUser.DobFrom : 1 == 1)
                //                        && (request.FilterUser.DobTo.HasValue ? u.DOB <= request.FilterUser.DobTo : 1 == 1)
                //                        && (!string.IsNullOrEmpty(request.FilterUser.FilterText) ?
                //                            (u.Email.Contains(request.FilterUser.FilterText)) ||
                //                            (u.PhoneNumber.Contains(request.FilterUser.FilterText)) ||
                //                            (u.UserCode.Contains(request.FilterUser.FilterText)) ||
                //                            (u.FirstName + " " + u.LastName).Contains(request.FilterUser.FilterText) : 1 == 1)
                //                        && u_ts != null && u_ts.Value != null
                //                       orderby u.CreatedDate descending
                //                       select new UserTokenDto
                //                       {

                //                           UserId = u_ts.UserId,
                //                           User = ObjectMapper.Map<UserDto>(u),
                //                           Value = u_ts.Value,
                //                       }
                //                     ).ToListAsync();

                //    }

                //    //List<NotificationHistory> listNotification = new List<NotificationHistory>();
                //    string content = !string.IsNullOrEmpty(request.Content) ? request.Content : string.Empty;
                //    var templateSymbols = NotificationTemplateSymbol.MessageContents;

                //    foreach (var user in userTokenQuery)
                //    {
                //        ReplaceContentTemplate(user.User, request.Content, templateSymbols, out string newContent);

                //        //listNotification.Add(new NotificationHistory()
                //        //{
                //        //    UserId = user.UserId,
                //        //    Status = false,
                //        //    SendDate = DateTime.UtcNow,
                //        //    Title = request.Title,
                //        //    Content = newContent,
                //        //    Type = request.Type,
                //        //    PushNotificationType = request.PushNotificationType,
                //        //});
                //        await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
                //        {
                //            PushNotificationType = request.PushNotificationType.Value,
                //            EntityId = null,
                //            Entity = EntityEnum.Campaign.ToString(),
                //            Title = request.Title,
                //            Content = newContent,
                //            Users =  new List<Guid>() { user.UserId }
                //        });

                //        //using (var client = new HttpClient())
                //        //{
                //        //    client.BaseAddress = new Uri("https://fcm.googleapis.com/v1/projects/qlvb-a33d2/messages:send");
                //        //    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                //        //    client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"Bearer {config.ServerKey}");
                //        //    client.DefaultRequestHeaders.TryAddWithoutValidation("Sender", $"id={config.MessagingSenderId}");

                //        //    var data = new
                //        //    {
                //        //        to = user.Value,
                //        //        notification = new { title = request.Title, body = newContent },
                //        //        priority = "high"
                //        //    };

                //        //    var json = JsonConvert.SerializeObject(data);
                //        //    var httpContent = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
                //        //    await client.PostAsync("", httpContent);
                //        //}
                //    }

                //    //await _notificationHistoryRepository.AddRangeAsync(listNotification);
                //}
                //else result.Message = "Config firebase not apply or serverkey, sender id is null";


                List<UserDto> users = new List<UserDto>();
                if (request.FilterUser != null)
                {
                    var entities = await (
                                   from u in _userRepository.GetQueryable().Where(x => !x.IsDelete && x.IsActive)
                                   join u_r in _userRoleRepository.GetQueryable() on u.Id equals u_r.UserId into u_rs
                                   from urss in u_rs.DefaultIfEmpty()


                                   where (request.FilterUser.ProvinceId.HasValue ? u.ProvinceId == request.FilterUser.ProvinceId : 1 == 1)
                                    && (request.FilterUser.DistrictId.HasValue ? u.DistrictId == request.FilterUser.DistrictId : 1 == 1)
                                    && (request.FilterUser.Gender.HasValue ? u.Gender == request.FilterUser.Gender : 1 == 1)
                                    && (request.FilterUser.RoleIds != null && request.FilterUser.RoleIds.Count > 0 ? request.FilterUser.RoleIds.Any(r => r == urss.RoleId) : 1 == 1)
                                    && (request.FilterUser.Phones != null && request.FilterUser.Phones.Count > 0 ? request.FilterUser.Phones.Any(r => r == u.PhoneNumber) : 1 == 1)
                                    && (request.FilterUser.DobFrom.HasValue ? u.DOB >= request.FilterUser.DobFrom : 1 == 1)
                                    && (request.FilterUser.DobTo.HasValue ? u.DOB <= request.FilterUser.DobTo : 1 == 1)
                                    && (!string.IsNullOrEmpty(request.FilterUser.FilterText) ?
                                        (u.Email.Contains(request.FilterUser.FilterText)) ||
                                        (u.PhoneNumber.Contains(request.FilterUser.FilterText)) ||
                                        (u.UserCode.Contains(request.FilterUser.FilterText)) ||
                                        (u.FirstName + " " + u.LastName).Contains(request.FilterUser.FilterText) : 1 == 1)
                                   orderby u.CreatedDate descending
                                   select u
                                 ).ToListAsync();

                    users = ObjectMapper.Map<List<User>, List<UserDto>>(entities);
                }

                string content = !string.IsNullOrEmpty(request.Content) ? request.Content : string.Empty;
                var templateSymbols = NotificationTemplateSymbol.MessageContents;

                foreach (var user in users)
                {
                    ReplaceContentTemplate(user, request.Content, templateSymbols, out string newContent);
                    await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
                    {
                        PushNotificationType = request.PushNotificationType.Value,
                        EntityId = null,
                        Entity = EntityEnum.Campaign.ToString(),
                        Title = request.Title,
                        Content = newContent,
                        Users = new List<Guid>() { user.Id }
                    });
                }

                return result;
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                return result;
            }
        }
        private string ReplaceContentTemplate(UserDto user, string content, Dictionary<string, string> symbols, out string result)
        {
            result = content;
            foreach (var item in symbols)
            {
                if (result.IndexOf(item.Value) > 0)
                {
                    switch (item.Value)
                    {
                        case "FULLNAME":
                            result = result.Replace("FULLNAME", user.FullName);
                            break;
                        case "FIRSTNAME":
                            result = result.Replace("FIRSTNAME", user.FirstName);
                            break;
                        case "LASTNAME":
                            result = result.Replace("LASTNAME", user.LastName);
                            break;
                        case "PHONE":
                            result = result.Replace("PHONE", user.PhoneNumber);
                            break;
                        case "CILINIC_NAME":
                            result = result.Replace("CILINIC_NAME", "");
                            break;
                        case "DOCTOR_NAME":
                            result = result.Replace("DOCTOR_NAME", "");
                            break;
                        case "RESULTS":
                            result = result.Replace("RESULTS", "");
                            break;
                        case "DOCTORADVICE":
                            result = result.Replace("DOCTORADVICE", "");
                            break;
                        case "EXAMINATION_FILE":
                            result = result.Replace("EXAMINATION_FILE", "");
                            break;
                        case "APPOINTMENT_DATE":
                            result = result.Replace("APPOINTMENT_DATE", "");
                            break;
                        case "APPOINTMENT_TIME":
                            result = result.Replace("APPOINTMENT_TIME", "");
                            break;
                        case "PATIENT_NAME":
                            result = result.Replace("PATIENT_NAME", "");
                            break;
                        case "PATIENT_CODE":
                            result = result.Replace("PATIENT_CODE", "");
                            break;
                        case "USER_EMAIL":
                            result = result.Replace("USER_EMAIL", user.Email);
                            break;
                        case "RE_EXAMINATION":
                            result = result.Replace("RE_EXAMINATION", "");
                            break;
                        default: break;
                    }
                }
            }
            return result;
        }
        public async Task<ApiResponseBase<string>> PushNotificationAsync(List<UserTokenDto> userTokenQuerys, string title, string content)
        {
            ApiResponseBase<string> result = new ApiResponseBase<string>();
            try
            {
                var config = await _appConfigRepository.FirstOrDefaultAsync(x => x.IsApply);
                if (config is not null && config.Firebase && !string.IsNullOrEmpty(config.MessagingSenderId) && !string.IsNullOrEmpty(config.ServerKey))
                {
                    List<NotificationHistory> listNotification = new List<NotificationHistory>();

                    foreach (var user in userTokenQuerys)
                    {
                        listNotification.Add(new NotificationHistory()
                        {
                            UserId = user.UserId,
                            Status = false,
                            SendDate = DateTime.UtcNow,
                            Title = title,
                            Content = content,
                            Type = NotificationType.Unknown,
                            PushNotificationType = null,
                        });

                        using (var client = new HttpClient())
                        {
                            client.BaseAddress = new Uri("https://fcm.googleapis.com");
                            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                            client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"key={config.ServerKey}");
                            client.DefaultRequestHeaders.TryAddWithoutValidation("Sender", $"id={config.MessagingSenderId}");

                            var json = JsonConvert.SerializeObject(new
                            {
                                to = user.Value,
                                notification = new { title = title, body = content },
                                priority = "high"
                            });
                            var httpContent = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
                            await client.PostAsync("/fcm/send", httpContent);
                        }
                    }

                    await _notificationHistoryRepository.AddRangeAsync(listNotification);
                }
                else result.Message = "Config firebase not apply or serverkey, sender id is null";

                return result;
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                return result;
            }
        }


        public async Task<ApiResponseBase<string>> PushNotificationAsync1(PushNotificationDto request)
        {
            ApiResponseBase<string> result = new ApiResponseBase<string>();
            try
            {
                var config = await _appConfigRepository.FirstOrDefaultAsync(x => x.IsApply);
                if (config is not null && config.Firebase && !string.IsNullOrEmpty(config.MessagingSenderId) && !string.IsNullOrEmpty(config.ServerKey))
                {

                    List<UserTokenDto> userTokenQuery = new List<UserTokenDto>();
                    if (request.FilterUser != null)
                    {
                        userTokenQuery = await (
                                       from u in _userRepository.GetQueryable().Where(x => !x.IsDelete && x.IsActive)
                                       join u_r in _userRoleRepository.GetQueryable() on u.Id equals u_r.UserId into u_rs
                                       from urss in u_rs.DefaultIfEmpty()

                                       join ut in _userTokenRepository.GetQueryable()
                                       on u.Id equals ut.UserId into u_t
                                       from u_ts in u_t.DefaultIfEmpty()

                                       where (request.FilterUser.ProvinceId.HasValue ? u.ProvinceId == request.FilterUser.ProvinceId : 1 == 1)
                                        && (request.FilterUser.DistrictId.HasValue ? u.DistrictId == request.FilterUser.DistrictId : 1 == 1)
                                        && (request.FilterUser.Gender.HasValue ? u.Gender == request.FilterUser.Gender : 1 == 1)
                                        && (request.FilterUser.RoleIds != null && request.FilterUser.RoleIds.Count > 0 ? request.FilterUser.RoleIds.Any(r => r == urss.RoleId) : 1 == 1)
                                        && (request.FilterUser.Phones != null && request.FilterUser.Phones.Count > 0 ? request.FilterUser.Phones.Any(r => r == u.PhoneNumber) : 1 == 1)
                                        && (request.FilterUser.DobFrom.HasValue ? u.DOB >= request.FilterUser.DobFrom : 1 == 1)
                                        && (request.FilterUser.DobTo.HasValue ? u.DOB <= request.FilterUser.DobTo : 1 == 1)
                                        && (!string.IsNullOrEmpty(request.FilterUser.FilterText) ?
                                            (u.Email.Contains(request.FilterUser.FilterText)) ||
                                            (u.PhoneNumber.Contains(request.FilterUser.FilterText)) ||
                                            (u.UserCode.Contains(request.FilterUser.FilterText)) ||
                                            (u.FirstName + " " + u.LastName).Contains(request.FilterUser.FilterText) : 1 == 1)
                                        && u_ts != null && u_ts.Value != null
                                       orderby u.CreatedDate descending
                                       select new UserTokenDto
                                       {

                                           UserId = u_ts.UserId,
                                           User = ObjectMapper.Map<UserDto>(u),
                                           Value = u_ts.Value,
                                       }
                                     ).ToListAsync();
                    }

                    List<NotificationHistory> listNotification = new List<NotificationHistory>();
                    string content = !string.IsNullOrEmpty(request.Content) ? request.Content : string.Empty;
                    var templateSymbols = NotificationTemplateSymbol.MessageContents;

                    foreach (var user in userTokenQuery)
                    {
                        ReplaceContentTemplate(user.User, request.Content, templateSymbols, out string newContent);

                        listNotification.Add(new NotificationHistory()
                        {
                            UserId = user.UserId,
                            Status = false,
                            SendDate = DateTime.UtcNow,
                            Title = request.Title,
                            Content = newContent,
                            Type = request.Type,
                            PushNotificationType = request.PushNotificationType,
                        });


                        using (var client = new HttpClient())
                        {
                            client.BaseAddress = new Uri("https://fcm.googleapis.com/v1/projects/hospital-d8ced/messages:send");
                            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                            client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"Bearer {request.BearerToken}");

                            Root rootObj = new Root();
                            rootObj.message = new Message();
                            rootObj.message.token = user.Value; //FCM Token id
                            //rootObj.message.data = new Data();
                            //rootObj.message.data.title = "Data Title";
                            //rootObj.message.data.body = "Data Body";
                            //rootObj.message.data.key_1 = "Sample Key";
                            //rootObj.message.data.key_2 = "Sample Key2";
                            rootObj.message.notification = new Notification();
                            rootObj.message.notification.title = request.Title;
                            rootObj.message.notification.body = newContent;
                            string jsonObj = JsonConvert.SerializeObject(rootObj, Formatting.Indented);

                            var data = new StringContent(jsonObj, Encoding.UTF8, "application/json");
                            data.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                            var response = await client.PostAsync("", data); // Calling The FCM httpv1 API

                            var jsonResponse = await response.Content.ReadAsStringAsync();
                            var responseObj = JsonConvert.DeserializeObject(jsonResponse);

                            //var json = JsonConvert.SerializeObject(data);
                            //var httpContent = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
                            //await client.PostAsync("", httpContent);
                        }
                    }

                    await _notificationHistoryRepository.AddRangeAsync(listNotification);
                }
                else result.Message = "Config firebase not apply or serverkey, sender id is null";

                return result;
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                return result;
            }
        }



    }
}




