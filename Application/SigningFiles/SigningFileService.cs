using Application.PushNotificationServices;
using Contract;
using Contract.PushNotifications;
using Contract.SigningFiles;
using Core.Const;
using Core.Enum;
using Domain.Notifications;
using Domain.SigningFiles;
using SqlServ4r.Repository.FileDocuments;
using SqlServ4r.Repository.Notifications;
using SqlServ4r.Repository.SigningFiles;
using Volo.Abp.DependencyInjection;

namespace Application.SigningFiles
{
    public class SigningFileService : ServiceBase, ISigningFileService, ITransientDependency
    {
        private readonly SigningFileRepository _signingFileRepository;
        private readonly NotificationRepository _notificationRepository;
        private readonly DocumentFileRepository _documentFileRepository;
        private readonly PushNotificationService _pushNotificationService;

        public SigningFileService(
            SigningFileRepository SigningFileRepository,
            NotificationRepository notificationRepository,
            DocumentFileRepository documentFileRepository,
            PushNotificationService pushNotificationService
        )
        {
            _signingFileRepository = SigningFileRepository;
            _notificationRepository = notificationRepository;
            _documentFileRepository = documentFileRepository;
            _pushNotificationService = pushNotificationService;
        }

        public async Task<ApiResponseBase<SigningFileResponseDto>> GetListAsync(
            SignFileFilterPagingDto req
        )
        {
            ApiResponseBase<SigningFileResponseDto> result =
                new ApiResponseBase<SigningFileResponseDto>();
            try
            {
                var entities = await _signingFileRepository.GetListWithNavigationProperties(req);

                return entities;
            }
            catch (Exception)
            {
                return result;
            }
        }

        public async Task<ApiResponseBase<string>> GetUrl(Guid id)
        {
            ApiResponseBase<string> result = new ApiResponseBase<string>();
            try
            {
                var entities = await _signingFileRepository.FirstOrDefaultAsync(x => x.Id == id);
                if (entities != null)
                {
                    result.Data = entities.FileUrl ?? string.Empty;
                }

                return result;
            }
            catch (Exception)
            {
                return result;
            }
        }

        public async Task<bool> SendNotificationForDepartmentUsersAndDefineUsers(
            List<SigningFileRequest> requests
        )
        {
            List<Notification> notifications = new List<Notification>();
            List<SigningFile> signFiles = new List<SigningFile>();
            try
            {
                if (!requests.Any())
                {
                    return false;
                }

                var file = await _documentFileRepository.FirstOrDefaultAsync(x =>
                    x.Id == requests[0].FileId
                );

                if (file == null)
                {
                    return false;
                }

                foreach (var request in requests.OrderBy(x => x.Order))
                {
                    signFiles.Add(
                        new SigningFile()
                        {
                            FileId = request.FileId,
                            SentDate = DateTime.Now,
                            ReceiverId = request.ReceiverId,
                            SenderId = request.Sender,
                            Order = request.Order,
                            SignType = request.SignType,
                            X = request.X,
                            Y = request.Y,
                            PageNumberSign = request.PageNumberSign,
                        }
                    );

                    notifications.Add(
                        new Notification()
                        {
                            Status = false,
                            ReceiverId = request.ReceiverId,
                            DestinationCode = request.FileId,
                            Type = Core.Enum.NotificationType.Sign, //trinh ky
                            Title = $"[Api.DocumentSignFile.Notification]:{file.Code}"
                        }
                    );
                }
                await _signingFileRepository.AddRangeAsync(signFiles);
                await _notificationRepository.AddRangeAsync(notifications);

                file.WaittingSign = true;
                file.SentSign = true;


                await _documentFileRepository.UpdateAsync(file);
                await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
                {
                    PushNotificationType = PushNotificationType.Firebase,
                    EntityId = requests[0].FileId,
                    Entity = EntityEnum.SigningFile.ToString(),
                    Title = NotificationForApp.NotificationTitle["SigningFile"],
                    Content = NotificationForApp.NotificationContent["SigningFile"],
                    Users = signFiles.Select(x => x.ReceiverId)
                     .Concat(signFiles.Select(x => x.SenderId))
                     .Distinct()
                     .ToList()
                });

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
