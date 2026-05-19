using Application.Identity.UserManager;
using Contract.AppConfigs;
using Contract.Identity.UserManager;
using Contract.PushNotifications;
using Domain.AppConfigs;
using Domain.PushNotifications;
using Microsoft.Extensions.Configuration;
using SqlServ4r.Helper;
using SqlServ4r.Repository.AppConfigs;
using SqlServ4r.Repository.NotificationHistories;
using SqlServ4r.Repository.PushNotifications;
using Volo.Abp.DependencyInjection;

namespace Application.PushNotificationServices
{
    public class PushNotificationService : ServiceBase, IPushNotificationService, ITransientDependency
    {
        private readonly AppConfigRepository _appConfigRepository;
        private readonly PushNotificationRepository _pushNotificationRepository;
        private readonly IConfiguration _configuration;
        private readonly UserManagerService _userManagerService;
        private readonly NotificationHistoryRepository _notificationHistoryRepository;

        public PushNotificationService(
            AppConfigRepository appConfigRepository,
            PushNotificationRepository pushNotificationRepository
                , IConfiguration configuration,
            UserManagerService userManagerService,
            NotificationHistoryRepository notificationHistoryRepository

           )
        {
            _pushNotificationRepository = pushNotificationRepository;
            _appConfigRepository = appConfigRepository;
            _notificationHistoryRepository = notificationHistoryRepository;
            _userManagerService = userManagerService;
            _configuration = configuration;
        }

        public async Task<bool> CreateAsync(TablePushNotificationDto input)
        {
            try
            {
                var item = ObjectMapper.Map<TablePushNotificationDto, PushNotification>(input);

                if (input.Roles != null && input.Roles.Count > 0)
                {
                    item.Roles = new List<PushNotificationRole>();

                    foreach (var role in input.Roles)
                    {
                        item.Roles.Add(new PushNotificationRole()
                        {
                            RoleId = role
                        });
                    }
                }

                if (input.Departments != null && input.Departments.Count > 0)
                {
                    item.Departments = new List<PushNotificationDepartment>();
                    foreach (var dep in input.Departments)
                    {
                        item.Departments.Add(new PushNotificationDepartment()
                        {
                            DepartmentId = dep
                        });
                    }
                }

                if (input.Users != null && input.Users.Count > 0)
                {
                    item.Users = new List<PushNotificationUser>();
                    foreach (var u in input.Users)
                    {
                        item.Users.Add(new PushNotificationUser()
                        {
                            UserId = u
                        });
                    }
                }

                await _pushNotificationRepository.AddAsync(item);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public void ExecutePushNotification()
        {            var pushNotifications = _pushNotificationRepository
                .GetListNotification(0, 5).Result;

            if (pushNotifications != null && pushNotifications.Count > 0)
            {
                List<UserTokenDto> listUserToken = null;

                foreach (var noti in pushNotifications)
                {
                    listUserToken = new List<UserTokenDto>();

                    if (noti.Roles != null && noti.Roles.Count > 0)
                    {
                        listUserToken = _userManagerService.GetListUserTokenByFilterAsync(new Contract.Firebases.PushNotificationDto
                        {
                            FilterUser = new UserFilterPagingModel { RoleIds = noti.Roles.Select(x => x.RoleId).ToList() }
                        }).Result;
                    }
                    else if (noti.Departments != null && noti.Departments.Count > 0)
                    {
                        listUserToken = _userManagerService.GetListUserTokenByFilterAsync(new Contract.Firebases.PushNotificationDto
                        {
                            FilterUser = new UserFilterPagingModel { DepartmentIds = noti.Departments.Select(x => x.DepartmentId).ToList() }
                        }).Result;
                    }
                    else if (noti.Users != null && noti.Users.Count > 0)
                    {
                        listUserToken = _userManagerService.GetListUserTokenByFilterAsync(new Contract.Firebases.PushNotificationDto
                        {
                            FilterUser = new UserFilterPagingModel { UserIds = noti?.Users?.Select(x => x.UserId).ToList() }
                        }).Result;
                    }

                    if (listUserToken.Count > 0)
                    {
                        switch (noti?.PushNotificationType)
                        {
                            case Core.Enum.PushNotificationType.Firebase:

                                var mess = SendNotification.PushNotificationAsync(listUserToken,
                                    noti.Title ?? "",
                                    noti.Content ?? "",
                                    noti.EntityId != null ? noti.EntityId.ToString() : "",
                                    _appConfigRepository,
                                    _notificationHistoryRepository
                                ).Result;

                                break;

                            case Core.Enum.PushNotificationType.ZaloOA:
                                break;

                            case Core.Enum.PushNotificationType.SMS:
                                break;

                            default:
                                break;
                        }
                    }

                    noti.IsSentNotification = true;
                }
                _pushNotificationRepository.UpdateRange(pushNotifications);
            }
        }
    }
}