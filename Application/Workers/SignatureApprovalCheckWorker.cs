using Contract.PushNotifications;
using Domain.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using SqlServ4r.Repository.Notifications;
using SqlServ4r.Repository.Signs.SignatureApprovals;

namespace Application.Workers
{
    public class SignatureApprovalCheckWorker : BackgroundService
    {
        private readonly SignatureApprovalRepository _signatureApprovalRepository;
        private readonly IPushNotificationService _pushNotificationService;
        private readonly NotificationRepository _notificationRepository;

        public SignatureApprovalCheckWorker(SignatureApprovalRepository signatureApprovalRepository,
                                            IPushNotificationService pushNotificationService,
                                            NotificationRepository notificationRepository)
        {
            _signatureApprovalRepository = signatureApprovalRepository ?? throw new ArgumentNullException(nameof(signatureApprovalRepository));
            _pushNotificationService = pushNotificationService ?? throw new ArgumentNullException(nameof(pushNotificationService));
            _notificationRepository = notificationRepository ?? throw new ArgumentNullException(nameof(notificationRepository));
        }
        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _ = Task.Run(async () =>
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    var dateNow = DateTime.Now.Date;
                    var allSignatureApprovalDeadlines = await _signatureApprovalRepository
                    .GetQueryable()
                    .AsNoTracking()
                    .Include(c => c.Signers)
                    .ThenInclude(c => c.User)
                    .Include(c => c.Receivers)
                    .ThenInclude(c => c.User)
                    .Where(c =>
                        c.Status == Core.Enum.ApprovalStatus.Pending
                        && c.Signers.Any(x => !x.IsDeleted && x.Status == Core.Enum.ApproverAction.None && x.ApprovalDeadline.Date < dateNow)
                    ).ToListAsync();

                    if (allSignatureApprovalDeadlines.Any())
                    {
                        var signatureIds = allSignatureApprovalDeadlines.Select(c => c.Id).ToList();
                        var alreadyNotifications = await _notificationRepository
                            .GetQueryable()
                            .AsNoTracking()
                            .Where(c => signatureIds.Contains(c.DestinationCode) && c.Type == Core.Enum.NotificationType.Sign)
                            .GroupBy(c => c.DestinationCode)
                            .Select(c => new
                            {
                                SignatureId = c.Key,
                                LastNotiDate = c.Max(x => x.SentDate).Date
                            })
                            .ToListAsync();

                        var needSendNotifications = allSignatureApprovalDeadlines;
                        if (alreadyNotifications != null && alreadyNotifications.Any())
                        {
                            needSendNotifications = allSignatureApprovalDeadlines.Where(c => !alreadyNotifications.Any(x => x.SignatureId == c.Id)).ToList();
                        }

                        if (needSendNotifications.Any())
                        {
                            List<Notification> sendingNotifications = new List<Notification>();

                            string template = "Phiếu đề xuất '{0}' đã quá hạn phê duyệt";
                            string templateNoti = "Người duyệt [{0}] chưa hoàn tất việc phê duyệt trong thời gian quy định.";
                            foreach (var approval in needSendNotifications)
                            {
                                var signers = approval.Signers.Where(c =>
                                    c.User != null
                                    && !c.IsDeleted
                                    && !c.User.IsDelete
                                    && c.Status == Core.Enum.ApproverAction.None
                                    && c.ApprovalDeadline.Date < dateNow
                                )
                                .OrderBy(c => c.Index)
                                .ToList();

                                var sendingUsers = approval.Receivers
                                    .Where(c => c.User != null && !c.User.IsDelete)
                                    .Select(c => c.UserId)
                                    .Distinct()
                                    .ToList();
                                sendingUsers ??= new List<Guid>();
                                sendingUsers.Add(approval.UserId);

                                if (!sendingUsers.Any())
                                {
                                    continue;
                                }

                                switch (approval.ApprovalProcess)
                                {
                                    case Core.Enum.ApprovalProcess.OnlyOneApprover:
                                    case Core.Enum.ApprovalProcess.AllApprover:
                                        await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
                                        {
                                            EntityId = approval.Id,
                                            Entity = "Signature",
                                            IsSentNotification = true,
                                            PushNotificationType = Core.Enum.PushNotificationType.Firebase,
                                            Title = string.Format(template, approval.Name),
                                            Users = sendingUsers,
                                            Content = string.Format(templateNoti, string.Join("; ", signers.Select(c => c.User?.FirstName + " " + c.User?.LastName)))
                                        });

                                        sendingNotifications.AddRange(sendingUsers.Select(userId => new Notification()
                                        {
                                            ReceiverId = userId,
                                            Content = string.Format(templateNoti, string.Join("; ", signers.Select(c => c.User?.FirstName + " " + c.User?.LastName))),
                                            DestinationCode = approval.Id,
                                            SentDate = DateTime.Now,
                                            Type = Core.Enum.NotificationType.Sign,
                                            Title = string.Format(template, approval.Name)
                                        }));
                                        break;

                                    case Core.Enum.ApprovalProcess.SequenceApprover:
                                        var nextSigner = signers.OrderBy(c => c.Index).FirstOrDefault();
                                        await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
                                        {
                                            EntityId = approval.Id,
                                            Entity = "Signature",
                                            IsSentNotification = true,
                                            PushNotificationType = Core.Enum.PushNotificationType.Firebase,
                                            Title = string.Format(template, approval.Name),
                                            Users = sendingUsers,
                                            Content = string.Format(templateNoti, nextSigner?.User?.FirstName + " " + nextSigner?.User?.LastName)
                                        });

                                        sendingNotifications.AddRange(sendingUsers.Select(userId => new Notification()
                                        {
                                            ReceiverId = userId,
                                            Content = string.Format(templateNoti, nextSigner?.User?.FirstName + " " + nextSigner?.User?.LastName),
                                            DestinationCode = approval.Id,
                                            SentDate = DateTime.Now,
                                            Type = Core.Enum.NotificationType.Sign,
                                            Title = string.Format(template, approval.Name)
                                        }));
                                        break;
                                }
                            }

                            if (sendingNotifications.Any())
                            {
                                sendingNotifications = sendingNotifications.DistinctBy(c => new { c.ReceiverId, c.Title }).ToList();
                                await _notificationRepository.AddRangeAsync(sendingNotifications);
                            }
                        }
                    }

                    await Task.Delay(TimeSpan.FromMinutes(30), stoppingToken); // Check every minute
                }
            }, stoppingToken);

            return Task.CompletedTask;
        }
    }
}
