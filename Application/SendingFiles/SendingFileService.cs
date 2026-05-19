using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading.Tasks;
using Application.Helpers;
using Application.Identity.UserManager;
using Application.PushNotificationServices;
using Contract.DocumentFiles;
using Contract.PushNotifications;
using Contract.SendingFiles;
using Contract.UnitReviews;
using Core.Const;
using Core.Enum;
using Core.Exceptions;
using Domain.Comments;
using Domain.DocumentFiles;
using Domain.MissionTasks;
using Domain.Notifications;
using Domain.SendingFiles;
using Domain.UserDepartments;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NuGet.Protocol.Plugins;
using SqlServ4r.Helper;
using SqlServ4r.Repository.AppConfigs;
using SqlServ4r.Repository.Comments;
using SqlServ4r.Repository.FileDocuments;
using SqlServ4r.Repository.NotificationHistories;
using SqlServ4r.Repository.Notifications;
using SqlServ4r.Repository.SendingFiles;
using SqlServ4r.Repository.UserDepartments;
using SqlServ4r.Repository.Users;
using Volo.Abp.DependencyInjection;
using static System.Net.WebRequestMethods;

namespace Application.SendingFiles
{
    public class SendingFileService : ServiceBase, ISendingFileService, ITransientDependency
    {
        private readonly SendingFileRepository _sendingFileRepository;
        private readonly NotificationRepository _notificationRepository;
        private readonly DocumentFileRepository _documentFileRepository;
        private readonly UserDepartmentRepository _userDepartmentRepository;
        private readonly AppConfigRepository _appConfigRepository;
        private readonly IWebHostEnvironment _environment;
        private readonly IConfiguration _configuration;
        private readonly UserRepository _userRepository;
        private readonly CommentRepository _commentRepository;
        private readonly NotificationHistoryRepository _notificationHistoryRepository;
        private readonly UserManagerService _userManagerService;
        private readonly PushNotificationService _pushNotificationService;

        public SendingFileService(
            SendingFileRepository SendingFileRepository,
            NotificationRepository notificationRepository,
            DocumentFileRepository documentFileRepository,
            AppConfigRepository appConfigRepository,
            IWebHostEnvironment environment,
            UserRepository userRepository,
            IConfiguration configuration,
            CommentRepository commentRepository,
            UserDepartmentRepository userDepartmentRepository,
            UserManagerService userManagerService,
            NotificationHistoryRepository notificationHistoryRepository,
            PushNotificationService pushNotificationService
        )
        {
            _sendingFileRepository = SendingFileRepository;
            _notificationRepository = notificationRepository;
            _documentFileRepository = documentFileRepository;
            _userDepartmentRepository = userDepartmentRepository;
            _userRepository = userRepository;
            _environment = environment;
            _configuration = configuration;
            _commentRepository = commentRepository;
            _userManagerService = userManagerService;
            _notificationHistoryRepository = notificationHistoryRepository;
            _appConfigRepository = appConfigRepository;
            _pushNotificationService = pushNotificationService;
        }

        public Task<SendingFileDto> CreateAsync(CreateUpdateSendingFileDto input)
        {
            throw new NotImplementedException();
        }

        public async Task<SendingFileDto> UpdateAsync(CreateUpdateSendingFileDto input, Guid id)
        {
            var item = await _sendingFileRepository.FirstOrDefaultAsync(x => x.Id == id);
            if (item == null)
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            var sendingFile = ObjectMapper.Map(input, item);
            await _sendingFileRepository.UpdateAsync(sendingFile);

            //var Myip = GetIP();


            var user = await _userRepository.FirstOrDefaultAsync(x => x.Id == input.ReceiverId);

            await _commentRepository.AddAsync(
                new Comment()
                {
                    Content =
                        $"[Api.DocumentFile.Seen]:{user.FirstName} {user.LastName} [AtDay] {DateTime.Now}",
                    ContentType = CommentContentType.System,
                    DestinationId = input.FileId,
                    CreatedBy = input.ReceiverId
                }
            );
            return ObjectMapper.Map<SendingFile, SendingFileDto>(sendingFile);
        }

        public string GetIP()
        {
            HttpClient client = new HttpClient();
            var result = client.GetStringAsync("https://jsonip.com/").Result;

            return result;
        }

        public Task DeleteAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<SendingFileDto>> CreateListAsync(
            List<CreateUpdateSendingFileDto> inputs
        )
        {
            return null;
        }

        public async Task<List<SendingFileDto>> SendNotificationForDepartmentUsersAndDefineUsers(
            SendingFileRequest request
        )
        {
            var userDepartments = await _userDepartmentRepository.GetListAsync(x =>
                request.DepartmentIds.Contains(x.DepartmentId)
            );
            var userIds = userDepartments.Select(x => x.UserId).ToList();
            userIds.AddRange(request.DefineUsers);
            userIds = userIds.Where(x => x != request.Sender).Distinct().ToList();

            var sendingFiles = new List<SendingFile>();

            foreach (var item in userIds)
            {
                sendingFiles.Add(
                    new SendingFile()
                    {
                        Status = false,
                        FileId = request.FileId,
                        IsRevoked = false,
                        SentDate = DateTime.Now,
                        ReceiverId = item,
                        SenderId = request.Sender
                    }
                );
            }

            await _sendingFileRepository.AddRangeAsync(sendingFiles);
            var notifications = new List<Notification>();
            var file = await _documentFileRepository.FirstOrDefaultAsync(x =>
                x.Id == request.FileId
            );
            foreach (var item in sendingFiles)
            {
                notifications.Add(
                    new Notification()
                    {
                        ReceiverId = item.ReceiverId,
                        DestinationCode = item.Id,
                        Type = Core.Enum.NotificationType.Document, //Van ban
                        Title = $"[Api.DocumentFile.Notification]:{file?.Code}"
                    }
                );
            }

            await _notificationRepository.AddRangeAsync(notifications);

            //send by email
            var config = await _appConfigRepository.FirstOrDefaultAsync(x => x.IsApply);
            if (config is not null)
            {
                if (config.EnableNotificationByEmail)
                {
                    userIds.Add(request.Sender);

                    //lọc tất cả email
                    var userInfos = _userRepository
                        .GetQueryable()
                        .Where(x => userIds.Contains(x.Id))
                        .Select(x => new
                        {
                            x.Id,
                            x.Email,
                            x.FirstName,
                            x.LastName
                        })
                        .ToList();

                    var emails = userInfos
                        .Where(x => !x.Email.IsNullOrWhiteSpace() && x.Id != request.Sender)
                        .Select(x => x.Email)
                        .ToList();
                    var sender = userInfos.FirstOrDefault(x => x.Id == request.Sender);

                    if (sender.Email.IsNullOrWhiteSpace())
                    {
                        throw new GlobalException(
                            HttpMessage.SendingFile.EmptyEmail,
                            HttpStatusCode.BadRequest
                        );
                    }

                    var emailContent = config.SendingEmailContent;
                    if (emailContent.IsNullOrWhiteSpace())
                    {
                        throw new GlobalException(
                            HttpMessage.SendingFile.EmailConfigContentNotFound,
                            HttpStatusCode.BadRequest
                        );
                    }

                    Task.Factory.StartNew(async () =>
                    {
                        var sendingEmail = new SendingEmail(
                            new EmailHostConfig()
                            {
                                From = config.MailName,
                                Host = config.MailHost,
                                Port = config.MailPort,
                                Password = config.Password,
                                Sender = $"{sender.FirstName}  {sender.LastName}"
                            }
                        );
                        try
                        {
                            emailContent = emailContent.Replace("[DoccumentName]", file.Name);
                            emailContent = emailContent.Replace("[Code]", file.Code);
                            emailContent = emailContent.Replace(
                                "[SentDay]",
                                DateTime.Now.ToString()
                            );
                            emailContent = emailContent.Replace(
                                "[URL]",
                                _configuration["Media:Client_Viewing_Document"] + file.Id
                            );

                            await sendingEmail.SendContent(
                                new EmailSendingContent()
                                {
                                    Body = emailContent,
                                    Subject = file.Name,
                                    ToEmails = emails,
                                },
                                false
                            );

                            var sentNames = userInfos
                                .Where(x => x.Id != request.Sender)
                                .Select(x => x.FirstName + x.LastName);
                            var successMessage = "You sent File to";
                            foreach (var person in sentNames)
                            {
                                successMessage += " " + person + ",";
                            }

                            successMessage += $"SendingDate:{DateTime.Now}";

                            sendingEmail.Config.Sender = "System BV";
                            await sendingEmail.SendContent(
                                new EmailSendingContent()
                                {
                                    Body = successMessage,
                                    Subject = "System 2023",
                                    ToEmails = new List<string>() { sender.Email },
                                }
                            );
                        }
                        catch (Exception e)
                        {
                            sendingEmail.Config.Sender = "System BV";
                            await sendingEmail.SendContent(
                                new EmailSendingContent()
                                {
                                    Body =
                                        $"Email sending System failed . Maybe the request is too big.Received Date:{DateTime.Now} ",
                                    Subject = "System 2023",
                                    ToEmails = new List<string>() { sender.Email },
                                }
                            );
                        }
                    });
                }
            }
            var user = await _userRepository.FirstOrDefaultAsync(x => x.Id == request.Sender);

            await _commentRepository.AddAsync(
                new Comment()
                {
                    Content =
                        $"[Api.DocumentFile.Send]:{user.FirstName} {user.LastName} [AtDay] {DateTime.Now}",
                    ContentType = CommentContentType.System,
                    DestinationId = request.FileId,
                    CreatedBy = request.Sender
                }
            );

            //send notification new file
            //var listUserToken = await _userManagerService.GetListUserTokenByFilterAsync(
            //    new Contract.Firebases.PushNotificationDto
            //    {
            //        FilterUser = new Contract.Identity.UserManager.UserFilterPagingModel
            //        {
            //            UserIds = userIds
            //        }
            //    }
            //);

            //await SendNotification.PushNotificationAsync(
            //    listUserToken,
            //    NotificationForApp.NotificationTitle["Document"],
            //    NotificationForApp
            //        .NotificationContent["ReceiveDocument"]
            //        .Replace("<<Id>>", file?.Name),
            //    _appConfigRepository,
            //    _notificationHistoryRepository
            //);

            //send notification new project
            await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
            {
                PushNotificationType = PushNotificationType.Firebase,
                EntityId = request.FileId,
                Entity = EntityEnum.File.ToString(),
                Title = NotificationForApp.NotificationTitle["Document"],
                Content = NotificationForApp.NotificationContent["ReceiveDocument"].Replace("<<Id>>", file?.Name),
                Users = userIds
            });
            return ObjectMapper.Map<List<SendingFile>, List<SendingFileDto>>(sendingFiles);
        }

        public async Task<SendingFileDto> GetAsync(Guid id)
        {
            var item = await _sendingFileRepository.FirstOrDefaultAsync(x => x.Id == id);
            if (item == null)
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            return ObjectMapper.Map<SendingFile, SendingFileDto>(item);
        }

        public async Task<DocumentFileDto> GetAndCheckSharedWithMe(
            CheckingSharedWithMeRequestDto request
        )
        {
            var myFile = await _documentFileRepository.FirstOrDefaultAsync(x =>
                x.Id == request.FileID
            );
            if (myFile is null)
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            if (myFile.CreatedBy == request.UserID)
                return ObjectMapper.Map<DocumentFile, DocumentFileDto>(myFile);

            var isSharedWithMe = await _sendingFileRepository
                .GetQueryable()
                .AnyAsync(x => x.FileId == request.FileID && x.ReceiverId == request.UserID);
            if (isSharedWithMe)
                return ObjectMapper.Map<DocumentFile, DocumentFileDto>(myFile);
            return null;
        }
    }
}
