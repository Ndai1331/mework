using Contract;
using Contract.Departments;
using Contract.PushNotifications;
using Contract.Signs.SignatureApprovals;
using Core.Const;
using Core.Exceptions;
using Core.Extension;
using Core.Helper;
using Domain.Departments;
using Domain.Notifications;
using Domain.Signs.SignatureApprovals;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml;
using OfficeOpenXml.Table;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using SignClass;
using Spire.Doc;
using SqlServ4r.Repository.Notifications;
using SqlServ4r.Repository.Positions;
using SqlServ4r.Repository.Signs.SignatureApprovals;
using SqlServ4r.Repository.Users;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.Signs.SignatureApprovals
{
    public class SignatureApprovalService : ServiceBase, ISignatureApprovalService, ITransientDependency
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;
        private readonly SignatureApprovalRepository _signatureApprovalRepository;
        private readonly SignatureApprovalDepartmentRepository _signatureApprovalDepartmentRepository;
        private readonly SignatureApprovalReceiverRepository _signatureApprovalReceiverRepository;
        private readonly SignatureApprovalSignerRepository _signatureApprovalSignerRepository;
        private readonly SignatureApprovalAttachRepository _signatureApprovalAttachRepository;
        private readonly UserRepository _userRepository;
        private readonly IPushNotificationService _pushNotificationService;
        private readonly NotificationRepository _notificationRepository;
        private readonly PositionRepository _positionRepository;

        public SignatureApprovalService(IConfiguration configuration,
                                        IWebHostEnvironment environment,
                                        SignatureApprovalRepository signatureApprovalRepository,
                                        SignatureApprovalDepartmentRepository signatureApprovalDepartmentRepository,
                                        SignatureApprovalReceiverRepository signatureApprovalReceiverRepository,
                                        SignatureApprovalSignerRepository signatureApprovalSignerRepository,
                                        SignatureApprovalAttachRepository signatureApprovalAttachRepository,
                                        UserRepository userRepository,
                                        IPushNotificationService pushNotificationService,
                                        NotificationRepository notificationRepository,
                                        PositionRepository positionRepository)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _environment = environment ?? throw new ArgumentNullException(nameof(environment));
            _signatureApprovalRepository = signatureApprovalRepository ?? throw new ArgumentNullException(nameof(signatureApprovalRepository));
            _signatureApprovalDepartmentRepository = signatureApprovalDepartmentRepository ?? throw new ArgumentNullException(nameof(signatureApprovalDepartmentRepository));
            _signatureApprovalReceiverRepository = signatureApprovalReceiverRepository ?? throw new ArgumentNullException(nameof(signatureApprovalReceiverRepository));
            _signatureApprovalSignerRepository = signatureApprovalSignerRepository ?? throw new ArgumentNullException(nameof(signatureApprovalSignerRepository));
            _signatureApprovalAttachRepository = signatureApprovalAttachRepository ?? throw new ArgumentNullException(nameof(signatureApprovalAttachRepository));
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _pushNotificationService = pushNotificationService ?? throw new ArgumentNullException(nameof(pushNotificationService));
            _notificationRepository = notificationRepository ?? throw new ArgumentNullException(nameof(notificationRepository));
            _positionRepository = positionRepository ?? throw new ArgumentNullException(nameof(positionRepository));
        }
        public async Task<SignatureApprovalDto> CreateAsync(CreateUpdateSignatureApprovalDto input)
        {
            (input.Name, input.Code) = TrimText(input.Name, input.Code);

            var entity = ObjectMapper.Map<SignatureApproval>(input);

            await _signatureApprovalRepository.InsertAsync(entity);

            if (input.Signers != null && input.Signers.Any())
            {
                input.Signers = input.Signers.Select((x, i) =>
                {
                    x.ApprovalId = entity.Id;
                    x.IsBaseSigner = true;
                    x.Index = i + 1;
                    return x;
                }).ToList();

                var signers = ObjectMapper.Map<List<SignatureApprovalSigner>>(input.Signers);
                await _signatureApprovalSignerRepository.AddRangeAsync(signers);
            }
            if (input.Departments != null && input.Departments.Any())
            {
                input.Departments = input.Departments.Select(x =>
                {
                    x.ApprovalId = entity.Id;
                    return x;
                }).ToList();

                var departments = ObjectMapper.Map<List<SignatureApprovalDepartment>>(input.Departments);
                await _signatureApprovalDepartmentRepository.AddRangeAsync(departments);
            }
            if (input.Receivers != null && input.Receivers.Any())
            {
                input.Receivers = input.Receivers.Select(x =>
                {
                    x.ApprovalId = entity.Id;
                    return x;
                }).ToList();

                var receivers = ObjectMapper.Map<List<SignatureApprovalReceiver>>(input.Receivers);
                await _signatureApprovalReceiverRepository.AddRangeAsync(receivers);
            }
            if (input.AttachFiles != null && input.AttachFiles.Any())
            {
                input.AttachFiles = input.AttachFiles.Select(x =>
                {
                    x.ApprovalId = entity.Id;
                    return x;
                }).ToList();

                var attachFiles = ObjectMapper.Map<List<SignatureApprovalAttach>>(input.AttachFiles);
                await _signatureApprovalAttachRepository.AddRangeAsync(attachFiles);
            }

            List<Notification> sendingNotifications = new List<Notification>();
            if (entity.Status == Core.Enum.ApprovalStatus.Pending)
            {
                if (input.Receivers != null && input.Receivers.Any())
                {
                    var notifications = input.Receivers.Where(c => c.Type == Core.Enum.ReceiverType.NotificationRecipient);
                    if (notifications.Any())
                    {
                        await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
                        {
                            EntityId = entity.Id,
                            Entity = "Signature",
                            IsSentNotification = true,
                            PushNotificationType = Core.Enum.PushNotificationType.Firebase,
                            Title = "Thông báo",
                            Users = notifications.Select(c => c.UserId).Distinct().ToList(),
                            Content = $"Bạn được chỉ định {Core.Enum.ReceiverType.NotificationRecipient.GetDescription().ToLowerInvariant()} văn bản '{entity.Name}'"
                        });

                        sendingNotifications.AddRange(
                            notifications.Select(c => new Notification()
                            {
                                ReceiverId = c.UserId,
                                Content = $"Bạn được chỉ định {Core.Enum.ReceiverType.NotificationRecipient.GetDescription().ToLowerInvariant()} văn bản '{entity.Name}'",
                                DestinationCode = entity.Id,
                                SentDate = DateTime.Now,
                                Type = Core.Enum.NotificationType.Sign,
                                Title = $"[Api.Signature.Notification]: " + entity.Name,
                            })
                        );
                    }
                    var processers = input.Receivers.Where(c => c.Type == Core.Enum.ReceiverType.Processer);
                    if (processers.Any())
                    {
                        await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
                        {
                            EntityId = entity.Id,
                            Entity = "Signature",
                            IsSentNotification = true,
                            PushNotificationType = Core.Enum.PushNotificationType.Firebase,
                            Title = "Thông báo",
                            Users = processers.Select(c => c.UserId).Distinct().ToList(),
                            Content = $"Bạn được chỉ định {Core.Enum.ReceiverType.Processer.GetDescription().ToLowerInvariant()} văn bản '{entity.Name}'"
                        });

                        sendingNotifications.AddRange(
                            processers.Select(c => new Notification()
                            {
                                ReceiverId = c.UserId,
                                Content = $"Bạn được chỉ định {Core.Enum.ReceiverType.Processer.GetDescription().ToLowerInvariant()} văn bản {entity.Name}'",
                                DestinationCode = entity.Id,
                                SentDate = DateTime.Now,
                                Type = Core.Enum.NotificationType.Sign,
                                Title = $"[Api.Signature.Processer]: " + entity.Name,
                            })
                        );
                    }
                }

                if (input.Signers != null && input.Signers.Any())
                {
                    if (entity.ApprovalProcess == Core.Enum.ApprovalProcess.SequenceApprover)
                    {
                        await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
                        {
                            EntityId = entity.Id,
                            Entity = "Signature",
                            IsSentNotification = true,
                            PushNotificationType = Core.Enum.PushNotificationType.Firebase,
                            Title = "Thông báo ký duyệt",
                            Users = input.Signers.OrderBy(c => c.Index).Take(1).Select(c => c.UserId).ToList(),
                            Content = $"Văn bản cần ký duyệt: '{entity.Name}'"
                        });

                        sendingNotifications.Add(new Notification()
                        {
                            ReceiverId = input.Signers.OrderBy(c => c.Index).Take(1).Select(c => c.UserId).FirstOrDefault(),
                            Content = $"Văn bản cần ký duyệt: '{entity.Name}'",
                            DestinationCode = entity.Id,
                            SentDate = DateTime.Now,
                            Type = Core.Enum.NotificationType.Sign,
                            Title = $"[Api.Signature.Notification]: Thông báo",
                        });
                    }
                    else
                    {
                        await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
                        {
                            EntityId = entity.Id,
                            Entity = "Signature",
                            IsSentNotification = true,
                            PushNotificationType = Core.Enum.PushNotificationType.Firebase,
                            Title = "Thông báo",
                            Users = input.Signers.Select(c => c.UserId).Distinct().ToList(),
                            Content = $"Văn bản cần ký duyệt: '{entity.Name}'"
                        });

                        sendingNotifications.AddRange(
                            input.Signers.Select(c => new Notification()
                            {
                                ReceiverId = c.UserId,
                                Content = $"Văn bản cần ký duyệt: '{entity.Name}'",
                                DestinationCode = entity.Id,
                                SentDate = DateTime.Now,
                                Type = Core.Enum.NotificationType.Sign,
                                Title = $"Ký duyệt: '{entity.Name}'",
                            })
                        );
                    }
                }

                if (sendingNotifications.Any())
                {
                    sendingNotifications = sendingNotifications.DistinctBy(c => new { c.ReceiverId, c.Content }).ToList();
                    await _notificationRepository.AddRangeAsync(sendingNotifications);
                }
            }

            return ObjectMapper.Map<SignatureApproval, SignatureApprovalDto>(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _signatureApprovalRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            entity.IsDelete = true;
            await _signatureApprovalRepository.UpdateAsync(entity);
        }

        public async Task<ApiResponseBase<SignatureApprovalSearchResponseDto>> GetAllAsync(SignatureApprovalFilter filter)
        {
            var result = new ApiResponseBase<SignatureApprovalSearchResponseDto>();
            try
            {
                result.Data = new SignatureApprovalSearchResponseDto();

                var entities = _signatureApprovalRepository
                .GetQueryable()
                .AsNoTracking()
                .Include(c => c.SignGroup)
                .Include(c => c.User)
                .Include(c => c.Departments)
                .ThenInclude(c => c.Department)
                .Include(c => c.Signers.Where(c => !c.IsDeleted))
                .Where(x => !x.IsDelete && x.SignGroup != null && !x.SignGroup.IsDeleted);

                if (!string.IsNullOrEmpty(filter.Code))
                {
                    entities = entities.Where(x => x.Code.Contains(filter.Code));
                }

                if (!string.IsNullOrEmpty(filter.Name))
                {
                    entities = entities.Where(x => x.Name.Contains(filter.Name));
                }

                if (!string.IsNullOrEmpty(filter.Note))
                {
                    entities = entities.Where(x => !string.IsNullOrEmpty(x.Desc) && x.Desc.Contains(filter.Note));
                }

                if (!string.IsNullOrEmpty(filter.MainContent))
                {
                    entities = entities.Where(x => !string.IsNullOrEmpty(x.MainContent) && x.MainContent.Contains(filter.MainContent));
                }

                if (filter.StartDay is not null)
                {
                    entities = entities.Where(x => x.CreatedDate.Date >= filter.StartDay.Value.Date);
                }

                if (filter.ApprovalDate is not null)
                {
                    entities = entities.Where(x => x.ApprovalDate.Date >= filter.ApprovalDate.Value.Date);
                }

                if (filter.SignedDate is not null)
                {
                    entities = entities.Where(x => x.SignedDate != null && x.SignedDate.Value.Date >= filter.SignedDate.Value.Date);
                }

                if (filter.EndDay is not null)
                {
                    entities = entities.Where(x => x.CreatedDate.Date <= filter.EndDay.Value.Date);
                }

                if (filter.DepartmentId is not null)
                {
                    entities = entities.Where(x => x.Departments.Any(c => c.DepartmentId == filter.DepartmentId));
                }

                if (!string.IsNullOrEmpty(filter.DepartmentName))
                {
                    entities = entities.Where(x => x.Departments.Any(c => c.Department != null && c.Department.Name.Contains(filter.DepartmentName)));
                }

                if (!string.IsNullOrEmpty(filter.Fullname))
                {
                    entities = entities.Where(x => x.User != null && $"{x.User.FirstName} {x.User.LastName}".Contains(filter.Fullname));
                }

                if (filter.SignGroupId is not null)
                {
                    entities = entities.Where(x => x.SignGroupId == filter.SignGroupId);
                }

                if (filter.ApprovalProcess is not null)
                {
                    entities = entities.Where(x => x.ApprovalProcess == filter.ApprovalProcess);
                }

                if (filter.Status is not null)
                {
                    entities = entities.Where(x => x.Status == filter.Status);
                }

                if (filter.IsExistByUserId != null && filter.IsExistByUserId == true && filter.UserId is not null)
                {
                    entities = entities.Where(x =>
                        x.UserId == filter.UserId
                        || x.Signers.Any(c =>
                            !c.IsDeleted
                            && c.UserId == filter.UserId
                            && (
                                (
                                    x.ApprovalProcess == Core.Enum.ApprovalProcess.SequenceApprover
                                    && (
                                        c.Index <= 1
                                        || x.Signers.Any(prev =>
                                            !prev.IsDeleted
                                            && prev.Index == c.Index - 1
                                            && prev.Status == Core.Enum.ApproverAction.Approve
                                        )
                                    )
                                    && (
                                        x.Signers.Any(prev =>
                                            !prev.IsDeleted
                                            && prev.Index == c.Index + 1
                                            && prev.Status == Core.Enum.ApproverAction.None
                                        )
                                        || !x.Signers.Any(prev =>
                                            !prev.IsDeleted
                                            && prev.Index == c.Index + 1
                                        )
                                    )
                                    || x.ApprovalProcess != Core.Enum.ApprovalProcess.SequenceApprover
                                )
                                && x.Status == Core.Enum.ApprovalStatus.Pending
                                || (
                                    x.Status == Core.Enum.ApprovalStatus.Approved
                                    && c.Status != Core.Enum.ApproverAction.None
                                )
                                || c.Status == Core.Enum.ApproverAction.Approve
                            )
                        )
                        || x.Receivers.Any(c => c.Type == Core.Enum.ReceiverType.NotificationRecipient && c.UserId == filter.UserId)
                    );
                }
                else
                {
                    if (filter.UserId is not null)
                    {
                        entities = entities.Where(x => x.UserId == filter.UserId);
                    }

                    if (filter.SignerId is not null)
                    {
                        var signerId = filter.SignerId.Value;

                        entities = entities.Where(x =>
                            x.Signers.Any(s =>
                                !s.IsDeleted
                                && s.Status != Core.Enum.ApproverAction.Forward
                                && s.Status != Core.Enum.ApproverAction.Authority
                                && s.UserId == signerId
                                && (
                                    x.ApprovalProcess == Core.Enum.ApprovalProcess.SequenceApprover
                                    && (
                                        s.Index <= 1
                                        && s.Status == Core.Enum.ApproverAction.None
                                        || x.Signers.Any(prev =>
                                            !prev.IsDeleted
                                            && prev.Index == s.Index - 1
                                            && prev.Status == Core.Enum.ApproverAction.Approve
                                        )
                                    )
                                    && (
                                        x.Signers.Any(prev =>
                                            !prev.IsDeleted
                                            && prev.Index == s.Index + 1
                                            && prev.Status == Core.Enum.ApproverAction.None
                                        )
                                        || !x.Signers.Any(prev =>
                                            !prev.IsDeleted
                                            && prev.Index == s.Index + 1
                                        )
                                    )
                                    || x.ApprovalProcess != Core.Enum.ApprovalProcess.SequenceApprover
                                )
                            )
                        );
                    }

                    if (filter.NotifierId is not null)
                    {
                        entities = entities.Where(x => x.Receivers.Any(c => c.Type == Core.Enum.ReceiverType.NotificationRecipient && c.UserId == filter.NotifierId));
                    }
                }

                result.Data.TotalItem = await entities.CountAsync();

                entities = entities.OrderByDescending(x => x.CreatedDate);
                if (filter.Take > 0)
                {
                    entities = entities.Skip(filter.Skip).Take(filter.Take);
                }

                result.Data.Result = ObjectMapper.Map<List<SignatureApproval>, List<SignatureApprovalDto>>(await entities.ToListAsync());
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }

        public async Task<List<DepartmentDto>> GetDepartmentsAsync(SignatureApprovalFilter filter)
        {
            var result = new List<DepartmentDto>();
            var entities = _signatureApprovalRepository
            .GetQueryable()
            .AsNoTracking()
            .Include(c => c.Departments)
            .ThenInclude(c => c.Department)
            .Where(x => !x.IsDelete && x.SignGroup != null && !x.SignGroup.IsDeleted);

            if (filter.StartDay is not null)
            {
                entities = entities.Where(x => x.CreatedDate.Date >= filter.StartDay.Value.Date);
            }

            if (filter.EndDay is not null)
            {
                entities = entities.Where(x => x.CreatedDate.Date <= filter.EndDay.Value.Date);
            }

            if (filter.SignGroupId is not null)
            {
                entities = entities.Where(x => x.SignGroupId == filter.SignGroupId);
            }

            if (filter.ApprovalProcess is not null)
            {
                entities = entities.Where(x => x.ApprovalProcess == filter.ApprovalProcess);
            }

            if (filter.Status is not null)
            {
                entities = entities.Where(x => x.Status == filter.Status);
            }

            if (filter.SignerId is not null)
            {
                entities = entities.Where(x => x.Signers.Any(c => !c.IsDeleted && c.UserId == filter.SignerId));
            }

            if (filter.NotifierId is not null)
            {
                entities = entities.Where(x => x.Receivers.Any(c => c.Type == Core.Enum.ReceiverType.NotificationRecipient && c.UserId == filter.NotifierId));
            }

            var departments = (await entities.ToListAsync())
                .SelectMany(c => c.Departments)
                .Select(c => c.Department ?? new Department())
                .Where(c => c.Id != Guid.Empty)
                .DistinctBy(c => c.Id)
                .ToList();
            result = ObjectMapper.Map<List<Department>, List<DepartmentDto>>(departments);

            return result;
        }

        public async Task<SignatureApprovalDto> GetByIdAsync(Guid id)
        {
            var entity = await _signatureApprovalRepository
                .GetQueryable()
                .AsNoTracking()
                .Include(c => c.SignGroup)
                .Include(c => c.User)
                .Include(c => c.AttachFiles)
                .Include(c => c.Departments)
                .ThenInclude(c => c.Department)
                .Include(c => c.Signers.Where(x => !x.IsDeleted))
                .ThenInclude(c => c.User)
                .Include(c => c.Receivers)
                .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (entity is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            var result = ObjectMapper.Map<SignatureApproval, SignatureApprovalDto>(entity);

            if (!File.Exists(entity.AbsolutePdfPath))
            {
                result.AbsolutePdfPath = null;
                result.URLPdf = null;
            }

            return result;
        }

        public async Task UpdateApprovalActionAsync(SignApprovalRequest request)
        {
            var entities = await _signatureApprovalSignerRepository
                .GetQueryable()
                .AsNoTracking()
                .Where(c =>
                    !c.IsDeleted
                    && request.Ids.Any(x => x == c.ApprovalId)
                    && c.UserId == request.SignerId
                    && (
                        c.Status == Core.Enum.ApproverAction.None
                        || c.Status == Core.Enum.ApproverAction.Returned
                        || c.Status == Core.Enum.ApproverAction.Approve
                        && request.Action == Core.Enum.ApproverAction.Cancel
                    )
                )
                .ToListAsync();

            if (entities == null || !entities.Any())
            {
                throw new GlobalException(HttpMessage.NoPermission, HttpStatusCode.Forbidden);
            }

            List<SignatureApprovalSigner> signers = entities
                .Where(c => c.Status == Core.Enum.ApproverAction.None)
                .GroupBy(c => c.ApprovalId)
                .Select(c => c.OrderBy(c => c.Index).First())
                .ToList();

            if (request.Action == Core.Enum.ApproverAction.Cancel)
            {
                var approvalSigners = entities
                        .Where(c => c.Status == Core.Enum.ApproverAction.Approve)
                        .ToList();

                _signatureApprovalSignerRepository.UpdateRange(approvalSigners.Select(x =>
                {
                    x.IsDeleted = true;
                    return x;
                }));

                await _signatureApprovalSignerRepository.AddRangeAsync(approvalSigners.Select(x =>
                {
                    x.Id = Guid.Empty;
                    x.IsDeleted = true;
                    x.IsBaseSigner = false;
                    x.Status = request.Action;
                    x.Note = !string.IsNullOrEmpty(request.Note) ? request.Note : "Hủy ký";
                    x.ApprovalDate = DateTime.Now;
                    x.CreatedDate = DateTime.Now;
                    return x;
                }));

                await _signatureApprovalSignerRepository.AddRangeAsync(approvalSigners.Select(x =>
                {
                    x.Id = Guid.Empty;
                    x.IsDeleted = false;
                    x.IsBaseSigner = false;
                    x.Status = Core.Enum.ApproverAction.None;
                    x.ApprovalDate = null;
                    x.Note = null;
                    x.CreatedDate = DateTime.Now;
                    return x;
                }));
            }
            else
            {
                if (signers != null && signers.Any())
                {
                    _signatureApprovalSignerRepository.UpdateRange(signers.Select(x =>
                    {
                        x.Status = request.Action;
                        x.Note = request.Note;
                        x.ApprovalDate = DateTime.Now;
                        if (request.Action == Core.Enum.ApproverAction.Forward)
                        {
                            x.IsDeleted = true;
                            x.IsBaseSigner = false;
                        }
                        return x;
                    }));
                }
            }

            if (request.RefSignerId != Guid.Empty && signers != null)
            {
                bool isBaseSigner = false;
                if (request.Action == Core.Enum.ApproverAction.Forward)
                {
                    var forwardSigner = await _signatureApprovalSignerRepository
                        .GetQueryable()
                        .AsNoTracking()
                        .Where(c => c.UserId == request.RefSignerId && c.IsBaseSigner && request.Ids.Any(x => x == c.ApprovalId))
                        .FirstOrDefaultAsync();

                    isBaseSigner = forwardSigner == null;
                }

                await _signatureApprovalSignerRepository
                    .AddRangeAsync(signers.Select(x =>
                    {
                        x.Id = Guid.Empty;
                        x.UserId = request.RefSignerId;
                        x.Status = Core.Enum.ApproverAction.None;
                        x.Note = null;
                        x.ApprovalDate = null;
                        x.ApprovalDeadline = DateTime.Now.AddDays(x.ApprovalDay);
                        x.CreatedDate = DateTime.Now;
                        x.IsDeleted = false;
                        x.IsBaseSigner = isBaseSigner;
                        return x;
                    }));
            }

            List<Notification> sendingNotifications = new List<Notification>();
            foreach (var approvalId in request.Ids)
            {
                try
                {
                    var approval = await _signatureApprovalRepository
                    .GetQueryable()
                    .AsNoTracking()
                    .Include(c => c.Receivers)
                    .Include(c => c.User)
                    .FirstOrDefaultAsync(c => approvalId == c.Id);

                    if (approval != null)
                    {
                        var selectedSigners = await _signatureApprovalSignerRepository.GetQueryable().AsNoTracking().Where(c => !c.IsDeleted && c.ApprovalId == approval.Id).ToListAsync();
                        if (selectedSigners == null)
                        {
                            selectedSigners = new List<SignatureApprovalSigner>();
                        }

                        switch (approval.ApprovalProcess)
                        {
                            case Core.Enum.ApprovalProcess.OnlyOneApprover:
                                if (request.Action == Core.Enum.ApproverAction.Cancel)
                                {
                                    approval.Status = Core.Enum.ApprovalStatus.Pending;
                                }
                                else
                                {
                                    if (selectedSigners.Any(c => c.Status == Core.Enum.ApproverAction.Approve))
                                    {
                                        approval.Status = Core.Enum.ApprovalStatus.Approved;
                                        approval.SignedDate = DateTime.Now;
                                    }
                                    else if (selectedSigners.Any(c => c.Status == Core.Enum.ApproverAction.Reject))
                                    {
                                        approval.Status = Core.Enum.ApprovalStatus.Rejected;
                                    }
                                    else if (selectedSigners.Any(c => c.Status == Core.Enum.ApproverAction.Returned))
                                    {
                                        approval.Status = Core.Enum.ApprovalStatus.Returned;
                                    }
                                }
                                break;
                            case Core.Enum.ApprovalProcess.SequenceApprover:
                            case Core.Enum.ApprovalProcess.AllApprover:
                                if (request.Action == Core.Enum.ApproverAction.Cancel)
                                {
                                    approval.Status = Core.Enum.ApprovalStatus.Pending;
                                }
                                else
                                {
                                    if (selectedSigners.Count(c => c.Status == Core.Enum.ApproverAction.Approve) == selectedSigners.Count(c => c.Status != Core.Enum.ApproverAction.Authority && c.Status != Core.Enum.ApproverAction.Forward))
                                    {
                                        approval.Status = Core.Enum.ApprovalStatus.Approved;
                                        approval.SignedDate = DateTime.Now;

                                        await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
                                        {
                                            EntityId = approval.Id,
                                            Entity = "Signature",
                                            IsSentNotification = true,
                                            PushNotificationType = Core.Enum.PushNotificationType.Firebase,
                                            Title = "Thông báo",
                                            Users = approval.Receivers.Select(c => c.UserId).Distinct().ToList(),
                                            Content = $"Văn bản đã được ký: '{approval.Name}'"
                                        });

                                        sendingNotifications.AddRange(
                                            approval.Receivers.Select(c => new Notification()
                                            {
                                                ReceiverId = c.UserId,
                                                Content = $"Văn bản đã được ký: '{approval.Name}'",
                                                DestinationCode = approval.Id,
                                                SentDate = DateTime.Now,
                                                Type = Core.Enum.NotificationType.Sign,
                                                Title = $"Văn bản đã được ký: " + approval.Name,
                                            })
                                        );
                                    }
                                    else if (selectedSigners.Any(c => c.Status == Core.Enum.ApproverAction.Reject))
                                    {
                                        approval.Status = Core.Enum.ApprovalStatus.Rejected;
                                        var signer = selectedSigners.FirstOrDefault(c => c.Status == Core.Enum.ApproverAction.Reject);
                                        await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
                                        {
                                            EntityId = approval.Id,
                                            Entity = "Signature",
                                            IsSentNotification = true,
                                            PushNotificationType = Core.Enum.PushNotificationType.Firebase,
                                            Title = "Thông báo",
                                            Users = approval.Receivers.Where(c => c.UserId != signer?.User?.Id).Select(c => c.UserId).Distinct().ToList(),
                                            Content = $"{signer?.User?.FirstName} {signer?.User?.LastName} đã từ chối ký duyệt văn bản: '{approval.Name}'"
                                        });

                                        sendingNotifications.AddRange(
                                            approval.Receivers
                                            .Where(c => c.UserId != signer?.User?.Id)
                                            .Select(c => new Notification()
                                            {
                                                ReceiverId = c.UserId,
                                                Content = $"{signer?.User?.FirstName} {signer?.User?.LastName} đã từ chối ký duyệt văn bản: '{approval.Name}'",
                                                DestinationCode = approval.Id,
                                                SentDate = DateTime.Now,
                                                Type = Core.Enum.NotificationType.Sign,
                                                Title = $"Từ chối: " + approval.Name,
                                            })
                                        );
                                    }
                                    else if (selectedSigners.Any(c => c.Status == Core.Enum.ApproverAction.Returned))
                                    {
                                        approval.Status = Core.Enum.ApprovalStatus.Returned;
                                        var signer = selectedSigners.FirstOrDefault(c => c.Status == Core.Enum.ApproverAction.Returned);
                                        await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
                                        {
                                            EntityId = approval.Id,
                                            Entity = "Signature",
                                            IsSentNotification = true,
                                            PushNotificationType = Core.Enum.PushNotificationType.Firebase,
                                            Title = "Thông báo",
                                            Users = approval.Receivers.Where(c => c.UserId != signer?.User?.Id).Select(c => c.UserId).Distinct().ToList(),
                                            Content = $"{signer?.User?.FirstName} {signer?.User?.LastName} đã trả lại văn bản: '{approval.Name}'"
                                        });

                                        sendingNotifications.AddRange(
                                            approval.Receivers
                                            .Where(c => c.UserId != signer?.User?.Id)
                                            .Select(c => new Notification()
                                            {
                                                ReceiverId = c.UserId,
                                                Content = $"{signer?.User?.FirstName} {signer?.User?.LastName} đã trả lại văn bản: '{approval.Name}'",
                                                DestinationCode = approval.Id,
                                                SentDate = DateTime.Now,
                                                Type = Core.Enum.NotificationType.Sign,
                                                Title = $"Trả lại: " + approval.Name,
                                            })
                                        );
                                    }

                                    if (approval.ApprovalProcess == Core.Enum.ApprovalProcess.SequenceApprover)
                                    {
                                        var nextSigner = selectedSigners.Where(c => c.Status == Core.Enum.ApproverAction.None)
                                            .OrderBy(c => c.Index)
                                            .FirstOrDefault();
                                        if (nextSigner != null)
                                        {
                                            await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
                                            {
                                                EntityId = approval.Id,
                                                Entity = "Signature",
                                                IsSentNotification = true,
                                                PushNotificationType = Core.Enum.PushNotificationType.Firebase,
                                                Title = "Thông báo cần phê duyệt: " + approval.Name,
                                                Users = new List<Guid>() { nextSigner.UserId },
                                                Content = $"Văn bản cần ký duyệt: '{approval.Name}'"
                                            });

                                            sendingNotifications.Add(new Notification()
                                            {
                                                ReceiverId = nextSigner.UserId,
                                                Content = $"Văn bản cần ký duyệt: '{approval.Name}'",
                                                DestinationCode = approval.Id,
                                                SentDate = DateTime.Now,
                                                Type = Core.Enum.NotificationType.Sign,
                                                Title = $"Cần phê duyệt: " + approval.Name,
                                            });
                                        }
                                    }
                                }
                                break;
                        }

                        approval = await PrepareFileSign(approval, request.Action == Core.Enum.ApproverAction.Approve ? request.SignerId : Guid.Empty);
                        await _signatureApprovalRepository.UpdateAsync(approval);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            if (sendingNotifications.Any())
            {
                sendingNotifications = sendingNotifications.DistinctBy(c => new { c.ReceiverId, c.Content }).ToList();
                await _notificationRepository.AddRangeAsync(sendingNotifications);
            }
        }

        public async Task<SignatureApprovalDto> UpdateAsync(CreateUpdateSignatureApprovalDto input, Guid id)
        {
            (input.Name, input.Code) = TrimText(input.Name, input.Code);

            var oldEntity = await _signatureApprovalRepository.GetQueryable()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
            if (oldEntity is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            var oldStatus = oldEntity.Status;

            var oldSigners = await _signatureApprovalSignerRepository
                .GetQueryable()
                .AsNoTracking()
                .Where(x => x.ApprovalId == id && !x.IsDeleted)
                .ToListAsync();

            var oldSignerIds = oldSigners?.Select(c => c.Id) ?? new List<Guid>();
            var removeIsFirstSigners = await _signatureApprovalSignerRepository
                .GetQueryable()
                .AsNoTracking()
                .Where(x => x.ApprovalId == id && x.IsBaseSigner && !oldSignerIds.Any(c => c == x.Id))
                .ToListAsync();
            var oldDepartments = await _signatureApprovalDepartmentRepository
                .GetQueryable()
                .AsNoTracking()
                .Where(x => x.ApprovalId == id)
                .ToListAsync();
            var oldReceivers = await _signatureApprovalReceiverRepository
                .GetQueryable()
                .AsNoTracking()
                .Where(x => x.ApprovalId == id)
                .ToListAsync();
            var oldAttachs = await _signatureApprovalAttachRepository
                .GetQueryable()
                .AsNoTracking()
                .Where(x => x.ApprovalId == id)
                .ToListAsync();

            var entity = ObjectMapper.Map(input, oldEntity);
            entity.CreatedDate = oldEntity.CreatedDate;
            entity.CreatedBy = oldEntity.CreatedBy;
            entity.ModifiedDate = DateTime.Now;

            await _signatureApprovalRepository.UpdateAsync(entity);

            List<SignatureApprovalSigner> removeSigners;
            List<SignatureApprovalSigner> addSigners = new List<SignatureApprovalSigner>();
            List<SignatureApprovalSigner> updateSigners = new List<SignatureApprovalSigner>();
            if (input.Signers == null || !input.Signers.Any())
            {
                removeSigners = oldSigners != null ? oldSigners : new List<SignatureApprovalSigner>();
            }
            else
            {
                input.Signers = input.Signers.Select((x, i) =>
                {
                    x.ApprovalId = entity.Id;
                    x.Index = i + 1;
                    return x;
                }).ToList();

                removeSigners = oldSigners != null ? oldSigners.Where(x => !input.Signers.Any(s => s.Id == x.Id)).ToList() : new List<SignatureApprovalSigner>();
                addSigners = ObjectMapper.Map<List<SignatureApprovalSigner>>(input.Signers.Where(x => x.IsAddNew));
                updateSigners = ObjectMapper.Map<List<SignatureApprovalSigner>>(input.Signers.Where(x => !x.IsAddNew));
            }

            if (removeIsFirstSigners.Any())
            {
                _signatureApprovalSignerRepository.UpdateRange(removeIsFirstSigners.Select(c =>
                {
                    c.IsBaseSigner = false;
                    return c;
                }));
            }
            if (removeSigners.Any())
            {
                _signatureApprovalSignerRepository.UpdateRange(removeSigners.Select(c =>
                {
                    c.IsDeleted = true;
                    c.IsBaseSigner = false;
                    return c;
                }));
            }
            if (updateSigners.Any())
            {
                _signatureApprovalSignerRepository.UpdateRange(updateSigners.Select(c => { c.IsBaseSigner = true; return c; }));
            }
            if (addSigners.Any())
            {
                await _signatureApprovalSignerRepository.AddRangeAsync(addSigners.Select(c => { c.IsBaseSigner = true; return c; }));
            }

            List<SignatureApprovalDepartment> removeDepartments;
            List<SignatureApprovalDepartment> addDepartments = new List<SignatureApprovalDepartment>();
            if (input.Departments == null || !input.Departments.Any())
            {
                removeDepartments = oldDepartments != null ? oldDepartments : new List<SignatureApprovalDepartment>();
            }
            else
            {
                input.Departments = input.Departments.Select(x =>
                {
                    x.ApprovalId = id;
                    return x;
                }).ToList();

                removeDepartments = oldDepartments != null ? oldDepartments.Where(x => !input.Departments.Any(s => s.Id == x.Id)).ToList() : new List<SignatureApprovalDepartment>();
                addDepartments = ObjectMapper.Map<List<SignatureApprovalDepartment>>(input.Departments.Where(x => x.Id == Guid.Empty));
            }

            if (removeDepartments.Any())
            {
                _signatureApprovalDepartmentRepository.RemoveRange(removeDepartments);
            }
            if (addDepartments.Any())
            {
                await _signatureApprovalDepartmentRepository.AddRangeAsync(addDepartments);
            }

            List<SignatureApprovalReceiver> removeReceivers;
            List<SignatureApprovalReceiver> addReceivers = new List<SignatureApprovalReceiver>();
            if (input.Receivers == null || !input.Receivers.Any())
            {
                removeReceivers = oldReceivers != null ? oldReceivers : new List<SignatureApprovalReceiver>();
            }
            else
            {
                input.Receivers = input.Receivers.Select(x =>
                {
                    x.ApprovalId = id;
                    return x;
                }).ToList();

                removeReceivers = oldReceivers != null ? oldReceivers.Where(x => !input.Receivers.Any(s => s.Id == x.Id)).ToList() : new List<SignatureApprovalReceiver>();
                addReceivers = ObjectMapper.Map<List<SignatureApprovalReceiver>>(input.Receivers.Where(x => x.Id == Guid.Empty));
            }

            if (removeReceivers.Any())
            {
                _signatureApprovalReceiverRepository.RemoveRange(removeReceivers);
            }
            if (addReceivers.Any())
            {
                await _signatureApprovalReceiverRepository.AddRangeAsync(addReceivers);
            }

            List<SignatureApprovalAttach> removeAttachs;
            List<SignatureApprovalAttach> addAttachs = new List<SignatureApprovalAttach>();
            if (input.AttachFiles == null || !input.AttachFiles.Any())
            {
                removeAttachs = oldAttachs != null ? oldAttachs : new List<SignatureApprovalAttach>();
            }
            else
            {
                input.AttachFiles = input.AttachFiles.Select(x =>
                {
                    x.ApprovalId = id;
                    return x;
                }).ToList();

                removeAttachs = oldAttachs != null ? oldAttachs.Where(x => !input.AttachFiles.Any(s => s.Id == x.Id)).ToList() : new List<SignatureApprovalAttach>();
                addAttachs = ObjectMapper.Map<List<SignatureApprovalAttach>>(input.AttachFiles.Where(x => x.Id == Guid.Empty));
            }

            List<string> filePaths = new List<string>();
            if (removeAttachs.Any())
            {
                filePaths = removeAttachs.Where(x => !string.IsNullOrEmpty(x.AbsolutePath)).Select(c => c.AbsolutePath ?? "").ToList();
                _signatureApprovalAttachRepository.RemoveRange(removeAttachs);
            }
            if (addAttachs.Any())
            {
                await _signatureApprovalAttachRepository.AddRangeAsync(addAttachs);
            }

            if (filePaths.Any())
            {
                foreach (var filePath in filePaths)
                {
                    FileHelper.RemoveFileAsync(filePath);
                }
            }

            if (entity.Status == Core.Enum.ApprovalStatus.Pending && entity.Status != oldStatus)
            {
                List<Notification> sendingNotifications = new List<Notification>();

                if (input.Receivers != null && input.Receivers.Any())
                {
                    // Chỉ định cho người nhận thông báo
                    var notifications = input.Receivers.Where(c => c.Type == Core.Enum.ReceiverType.NotificationRecipient);
                    if (notifications.Any())
                    {
                        await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
                        {
                            EntityId = entity.Id,
                            Entity = "Signature",
                            IsSentNotification = true,
                            PushNotificationType = Core.Enum.PushNotificationType.Firebase,
                            Title = "Chỉ định: " + entity.Name,
                            Users = notifications.Select(c => c.UserId).Distinct().ToList(),
                            Content = $"Bạn được chỉ định {Core.Enum.ReceiverType.NotificationRecipient.GetDescription().ToLowerInvariant()} văn bản '{entity.Name}'"
                        });

                        sendingNotifications.AddRange(
                            notifications.Select(c => new Notification()
                            {
                                ReceiverId = c.UserId,
                                Content = $"Bạn được chỉ định {Core.Enum.ReceiverType.NotificationRecipient.GetDescription().ToLowerInvariant()} văn bản '{entity.Name}'",
                                DestinationCode = entity.Id,
                                SentDate = DateTime.Now,
                                Type = Core.Enum.NotificationType.Sign,
                                Title = $"Chỉ định: " + entity.Name,
                            })
                        );
                    }

                    // Chỉ định cho người xử lý
                    var processers = input.Receivers.Where(c => c.Type == Core.Enum.ReceiverType.Processer);
                    if (processers.Any())
                    {
                        await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
                        {
                            EntityId = entity.Id,
                            Entity = "Signature",
                            IsSentNotification = true,
                            PushNotificationType = Core.Enum.PushNotificationType.Firebase,
                            Title = "Chỉ định: " + entity.Name,
                            Users = processers.Select(c => c.UserId).Distinct().ToList(),
                            Content = $"Bạn được chỉ định {Core.Enum.ReceiverType.Processer.GetDescription().ToLowerInvariant()} văn bản '{entity.Name}'"
                        });

                        sendingNotifications.AddRange(
                            processers.Select(c => new Notification()
                            {
                                ReceiverId = c.UserId,
                                Content = $"Bạn được chỉ định {Core.Enum.ReceiverType.Processer.GetDescription().ToLowerInvariant()} văn bản '{entity.Name}'",
                                DestinationCode = entity.Id,
                                SentDate = DateTime.Now,
                                Type = Core.Enum.NotificationType.Sign,
                                Title = $"Chỉ định: " + entity.Name,
                            })
                        );
                    }
                }

                if (input.Signers != null && input.Signers.Any())
                {
                    if (entity.ApprovalProcess == Core.Enum.ApprovalProcess.SequenceApprover)
                    {
                        await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
                        {
                            EntityId = entity.Id,
                            Entity = "Signature",
                            IsSentNotification = true,
                            PushNotificationType = Core.Enum.PushNotificationType.Firebase,
                            Title = "Cần ký duyệt: " + entity.Name,
                            Users = input.Signers.OrderBy(c => c.Index).Take(1).Select(c => c.UserId).ToList(),
                            Content = $"Văn bản cần ký duyệt: '{entity.Name}'"
                        });

                        sendingNotifications.AddRange(
                            input.Signers.OrderBy(c => c.Index).Take(1).Select(c => new Notification()
                            {
                                ReceiverId = c.UserId,
                                Content = $"Cần ký duyệt: '{entity.Name}'",
                                DestinationCode = entity.Id,
                                SentDate = DateTime.Now,
                                Type = Core.Enum.NotificationType.Sign,
                                Title = $"Cần ký duyệt: " + entity.Name,
                            })
                        );
                    }
                    else
                    {
                        await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
                        {
                            EntityId = entity.Id,
                            Entity = "Signature",
                            IsSentNotification = true,
                            PushNotificationType = Core.Enum.PushNotificationType.Firebase,
                            Title = "Thông báo",
                            Users = input.Signers.Select(c => c.UserId).Distinct().ToList(),
                            Content = $"Văn bản cần ký duyệt: '{entity.Name}'"
                        });

                        sendingNotifications.AddRange(
                            input.Signers.Select(c => new Notification()
                            {
                                ReceiverId = c.UserId,
                                Content = $"Văn bản cần ký duyệt: '{entity.Name}'",
                                DestinationCode = entity.Id,
                                SentDate = DateTime.Now,
                                Type = Core.Enum.NotificationType.Sign,
                                Title = $"[Api.Signature.Notification]: Thông báo",
                            })
                        );
                    }
                }

                if (sendingNotifications.Any())
                {
                    sendingNotifications = sendingNotifications.DistinctBy(c => new { c.ReceiverId, c.Content }).ToList();
                    await _notificationRepository.AddRangeAsync(sendingNotifications);
                }
            }
            return ObjectMapper.Map<SignatureApproval, SignatureApprovalDto>(entity);
        }

        private static (string Name, string Code) TrimText(string name, string code)
        {
            return (name.Trim(), code.Trim().ToUpper());
        }

        public async Task CreatePdfFileAsync(Guid approvalId, Guid signerId)
        {
            try
            {
                var approval = await _signatureApprovalRepository
                    .GetQueryable()
                    .AsNoTracking()
                    .Include(c => c.User)
                    .FirstOrDefaultAsync(x => x.Id == approvalId);

                if (approval == null)
                {
                    throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
                }

                if (approval.Status == Core.Enum.ApprovalStatus.Draft)
                {
                    return;
                }

                approval = await PrepareFileSign(approval, signerId);
                await _signatureApprovalRepository.UpdateAsync(approval);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        public async Task<ApiResponseBase<byte[]>> ExportExcel(SignatureApprovalFilter filters)
        {
            ApiResponseBase<byte[]> result = new ApiResponseBase<byte[]>();
            try
            {
                filters.Skip = 0;
                filters.Take = int.MaxValue;
                var signatures = await GetAllAsync(filters);
                var excelResultData = signatures.Data.Result.Select((x, i) => new
                {
                    STT = i + 1,
                    SendDate = $"{x.ApprovalDate:dd/MM/yyyy}",
                    Sender = x.Fullname,
                    x.Code,
                    x.Name,
                    Department = x.DepartmentName,
                    SignGroup = x.SignGroupName,
                    x.Desc,
                    MainContent = HtmlToPlainText(x.MainContent),
                    Status = x.Status.GetDescriptionOrName(),
                }).OrderBy(c => c.SendDate);

                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using ExcelPackage pack = new ExcelPackage();
                ExcelWorksheet ws = pack.Workbook.Worksheets.Add(DateTime.Now.ToString("yyyy-MM-dd"));
                ws.Cells["A1"].LoadFromCollection(excelResultData, true, TableStyles.Light1);
                var table = ws.Tables.FirstOrDefault();
                if (table != null)
                {
                    table.ShowFilter = false;
                }

                int stt = 1;
                ws.Cells[1, stt++].Value = "STT";
                ws.Cells[1, stt++].Value = "Ngày gửi";
                ws.Cells[1, stt++].Value = "Người gửi";
                ws.Cells[1, stt++].Value = "Mã đề xuất";
                ws.Cells[1, stt++].Value = "Tên đề xuất";
                ws.Cells[1, stt++].Value = "Phòng ban";
                ws.Cells[1, stt++].Value = "Nhóm đề xuất";
                ws.Cells[1, stt++].Value = "Mô tả đề xuất";
                ws.Cells[1, stt++].Value = "Nội dung";
                ws.Cells[1, stt].Value = "Trạng thái";

                ws.Column(2).Width = 12;
                ws.Column(3).Width = 20;
                ws.Column(4).Width = 12;
                ws.Column(5).Width = 30;
                ws.Column(7).Width = 40;
                ws.Column(6).Width = 80;
                ws.Column(8).Width = 80;
                ws.Column(9).Width = 80;
                ws.Column(10).Width = 20;

                int totalRows = excelResultData.Count() + 1;
                int totalCols = 10;
                ws.Cells[2, 1, totalRows, totalCols].Style.WrapText = true;

                result.Data = await pack.GetAsByteArrayAsync();
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }

        #region Private Method
        public static string HtmlToPlainText(string html)
        {
            if (string.IsNullOrWhiteSpace(html))
            {
                return string.Empty;
            }

            // Keep a copy we will operate on
            string working = html;

            // 1. Preserve <pre> blocks (they keep whitespace exactly). Replace with placeholders.
            var preBlocks = new List<string>();
            working = System.Text.RegularExpressions.Regex.Replace(
                working,
                @"<pre\b[^>]*>(.*?)</pre>",
                match =>
                {
                    var inner = match.Groups[1].Value;
                    // Decode entities inside pre and keep as-is
                    var decoded = System.Net.WebUtility.HtmlDecode(inner);
                    preBlocks.Add(decoded);
                    return $"__HTML_PRE_PLACEHOLDER_{preBlocks.Count - 1}__";
                },
                System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.Singleline
            );

            // 2. Remove script and style blocks entirely
            working = System.Text.RegularExpressions.Regex.Replace(working, @"<(script|style)\b[^>]*>.*?</\1>", string.Empty,
                System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.Singleline);

            // 3. Normalize some entity based whitespace to explicit characters
            // Decode entities early for easier handling
            working = System.Net.WebUtility.HtmlDecode(working);

            // Replace em-space/ en-space with tab
            working = working.Replace("\u2003", "\t").Replace("\u2002", "\t"); // &emsp; &ensp;

            // Replace sequences of non-breaking spaces (NBSP \u00A0)
            working = System.Text.RegularExpressions.Regex.Replace(working, @"\u00A0{4,}", "\t"); // many NBSP -> tab
            working = working.Replace("\u00A0", " ");

            // 4. Handle line-breaks and block tags
            // Convert <br> tags to newlines
            working = System.Text.RegularExpressions.Regex.Replace(working, @"<br\s*/?>", "\n", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            // Add newline for common block-level closing tags (paragraphs get an extra newline)
            var blocks = new[]
            {
                "p","div","section","header","footer","article","nav","aside",
                "h1","h2","h3","h4","h5","h6",
                "tr","table","thead","tbody","tfoot","caption",
                "form","fieldset"
            };
            foreach (var tag in blocks)
            {
                // closing tags -> newline
                working = System.Text.RegularExpressions.Regex.Replace(working, $@"</{tag}\s*>", "\n", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                // opening tags -> newline (some tags like div may start a new line)
                working = System.Text.RegularExpressions.Regex.Replace(working, $@"<{tag}\b[^>]*>", "\n", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            }

            // Handle list items: prefix with "- " and append newline after
            working = System.Text.RegularExpressions.Regex.Replace(working, @"<li\b[^>]*>", "\n- ", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            working = System.Text.RegularExpressions.Regex.Replace(working, @"</li\s*>", "\n", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            // Replace <ul>, <ol> with newlines to visually separate lists
            working = System.Text.RegularExpressions.Regex.Replace(working, @"<(ul|ol)\b[^>]*>", "\n", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            working = System.Text.RegularExpressions.Regex.Replace(working, @"</(ul|ol)\s*>", "\n", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            // 5. Remove all remaining tags
            working = System.Text.RegularExpressions.Regex.Replace(working, @"<[^>]+>", string.Empty, System.Text.RegularExpressions.RegexOptions.Singleline);

            // 6. Decode any remaining entities just in case
            working = System.Net.WebUtility.HtmlDecode(working);

            // 7. Restore preserved <pre> blocks into their placeholders (exactly as captured)
            for (int i = 0; i < preBlocks.Count; i++)
            {
                var placeholder = $"__HTML_PRE_PLACEHOLDER_{i}__";
                working = working.Replace(placeholder, preBlocks[i]);
            }

            // 8. Normalize line endings to \n
            working = working.Replace("\r\n", "\n").Replace("\r", "\n");

            // 9. Collapse multiple spaces but preserve tabs and newlines.
            // Replace sequences of spaces >1 (not including \n or \t) with a single space.
            working = System.Text.RegularExpressions.Regex.Replace(working, @"[ ]{2,}", " ");

            // 10. Collapse multiple newlines to a maximum of two to avoid huge gaps
            working = System.Text.RegularExpressions.Regex.Replace(working, @"\n{3,}", "\n\n");

            // Trim leading/trailing whitespace on each line, but preserve indentation (tabs)
            var lines = working.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                // Trim spaces but keep leading tabs
                lines[i] = lines[i].TrimEnd();
                // Optionally remove stray leading spaces but keep leading tabs
                lines[i] = System.Text.RegularExpressions.Regex.Replace(lines[i], @"^[ ]+", string.Empty);
            }
            working = string.Join("\n", lines);

            // Final overall trim
            working = working.Trim();

            return working;
        }

        async Task<SignatureApproval> PrepareFileSign(SignatureApproval approval, Guid signerId)
        {
            int index = 0;

            var heightOfSign = $"{_configuration["SignConfig:SignSize:Height"]}";
            var widthOfDigiSign = $"{_configuration["SignConfig:DigitalSize:Width"]}";
            var heightOfDigiSign = $"{_configuration["SignConfig:DigitalSize:Height"]}";
            var signType = $"{_configuration["SignConfig:DigitalSize:SignType"]}";

            if (!int.TryParse(heightOfSign, out int heightOfSignVal))
            {
                heightOfSignVal = 40;
            }

            if (!int.TryParse(widthOfDigiSign, out int widthOfDigiSignVal))
            {
                widthOfDigiSignVal = 150;
            }

            if (!int.TryParse(heightOfDigiSign, out int heightOfDigiSignVal))
            {
                heightOfDigiSignVal = 70;
            }

            if (!int.TryParse(signType, out int signTypeVal))
            {
                signTypeVal = 2;
            }

            if (!File.Exists(approval.AbsolutePath))
            {
                throw new GlobalException(HttpMessage.TemplateNotFound, HttpStatusCode.BadRequest);
            }

            var selectedSigners = await _signatureApprovalSignerRepository
                .GetQueryable()
                .AsNoTracking()
                .Include(c => c.User)
                .Where(c => !c.IsDeleted && c.ApprovalId == approval.Id)
                .ToListAsync();
            if (selectedSigners == null)
            {
                selectedSigners = new List<SignatureApprovalSigner>();
            }

            var selectedPositionIds = selectedSigners.Select(c => c.User?.PositionId).Where(c => c != null).ToList();
            if (approval.User != null && approval.User.PositionId != null && !selectedPositionIds.Any(c => c == approval.User.PositionId))
            {
                selectedPositionIds.Add(approval.User.PositionId);
            }

            var positions = await _positionRepository
                .GetQueryable()
                .AsNoTracking()
                .Where(c => selectedPositionIds.Contains(c.Id))
                .ToListAsync();
            bool isCeateNew = !string.IsNullOrEmpty(approval.AbsolutePdfPath) && !File.Exists(approval.AbsolutePdfPath);

            if (signerId == Guid.Empty || string.IsNullOrEmpty(approval.AbsolutePdfPath) || !File.Exists(approval.AbsolutePdfPath))
            {
                Document document = new Document();
                document.LoadFromFile(approval.AbsolutePath);

                DocumentHelper.FindAndReplaceString(ref document, "<<Datecreated>>", approval.CreatedDate.ToString("dd/MM/yyyy"));
                DocumentHelper.FindAndReplaceString(ref document, "<<Day>>", approval.CreatedDate.ToString("dd"));
                DocumentHelper.FindAndReplaceString(ref document, "<<Month>>", approval.CreatedDate.ToString("MM"));
                DocumentHelper.FindAndReplaceString(ref document, "<<Year>>", approval.CreatedDate.ToString("yyyy"));
                DocumentHelper.FindAndReplaceString(ref document, "<<ContentToBeApproved>>", approval.MainContent ?? string.Empty, isHtml: true);
                DocumentHelper.FindAndReplaceString(ref document, $"<<ViTriLamViec>>", positions.FirstOrDefault(c => c.Id == approval.User?.PositionId)?.Name ?? string.Empty);

                string signUrl = string.Empty;

                if (approval.User != null)
                {
                    signUrl = approval.User.SignImgageUrl ?? string.Empty;
                }

                if (!string.IsNullOrEmpty(signUrl))
                {
                    DocumentHelper.FindAndReplaceString(ref document, "<<PreparedBySign>>", $"<<SignPrepare>>");
                }
                else
                {
                    DocumentHelper.FindAndReplaceString(ref document, "<<PreparedBySign>>", string.Empty);
                }
                DocumentHelper.FindAndReplaceString(ref document, "<<PreparedFullName>>", $"{approval.User?.FirstName} {approval.User?.LastName}");

                var userDepartment = await _userRepository.GetQueryable()
                    .AsNoTracking()
                    .Include(c => c.UserDepartments)
                    .ThenInclude(c => c.Department)
                    .FirstOrDefaultAsync(x => x.Id == approval.UserId);

                string departmentName = userDepartment?.UserDepartments?.Select(c => c.Department.Name).FirstOrDefault() ?? string.Empty;
                DocumentHelper.FindAndReplaceString(ref document, "<<Department>>", $"{departmentName}");

                switch (approval.ApprovalProcess)
                {
                    case Core.Enum.ApprovalProcess.OnlyOneApprover:
                        index++;
                        var signer = selectedSigners.FirstOrDefault();
                        if (signer != null)
                        {
                            DocumentHelper.FindAndReplaceString(ref document, $"<<Sign{index:00}>>", $"<<DS{signer.Index:00}>>");
                            DocumentHelper.FindAndReplaceString(ref document, $"<<FullName{index:00}>>", $"{signer.User?.FirstName} {signer.User?.LastName}");
                            DocumentHelper.FindAndReplaceString(ref document, $"<<NoteContent{index:00}>>", $"<<NT{signer.Index:00}>>");
                            DocumentHelper.FindAndReplaceString(ref document, $"<<ViTriLamViec{index:00}>>", positions.FirstOrDefault(c => c.Id == signer.User?.PositionId)?.Name ?? string.Empty);
                        }
                        else
                        {
                            DocumentHelper.FindAndReplaceString(ref document, $"<<Sign{index:00}>>", $"");
                            DocumentHelper.FindAndReplaceString(ref document, $"<<FullName{index:00}>>", $"");
                            DocumentHelper.FindAndReplaceString(ref document, $"<<NoteContent{index:00}>>", $"");
                            DocumentHelper.FindAndReplaceString(ref document, $"<<ViTriLamViec{index:00}>>", "");
                        }
                        break;

                    case Core.Enum.ApprovalProcess.AllApprover:
                    case Core.Enum.ApprovalProcess.SequenceApprover:
                        foreach (var item in selectedSigners.OrderBy(x => x.Index))
                        {
                            index++;
                            DocumentHelper.FindAndReplaceString(ref document, $"<<Sign{index:00}>>", $"<<DS{item.Index:00}>>");
                            DocumentHelper.FindAndReplaceString(ref document, $"<<FullName{index:00}>>", $"{item.User?.FirstName} {item.User?.LastName}");
                            DocumentHelper.FindAndReplaceString(ref document, $"<<NoteContent{index:00}>>", $"<<NT{item.Index:00}>>");
                            DocumentHelper.FindAndReplaceString(ref document, $"<<ViTriLamViec{index:00}>>", positions.FirstOrDefault(c => c.Id == item.User?.PositionId)?.Name ?? string.Empty);
                        }
                        break;
                }

                for (int i = index + 1; i <= 10; i++)
                {
                    DocumentHelper.FindAndReplaceString(ref document, $"<<Sign{i:00}>>", $"");
                    DocumentHelper.FindAndReplaceString(ref document, $"<<FullName{i:00}>>", $"");
                    DocumentHelper.FindAndReplaceString(ref document, $"<<NoteContent{i:00}>>", $"");
                    DocumentHelper.FindAndReplaceString(ref document, $"<<ViTriLamViec{index:00}>>", "");
                }

                string pathBase = Path.GetFullPath(Path.Combine(
                    _environment.WebRootPath,
                    $"{_configuration["Media:DOCUMENT_FILE"]}",
                    $"{approval.CreatedDate:dd-MM-yyyy}"
                ));
                string storageFileName = $"{DateTime.Now:yyyyMMddHHmmss}_" + Path.GetFileNameWithoutExtension(approval.FileName);
                string baseUrl = $"{_configuration["Media:BASE_DOCUMENT_FILE_URL"]}/{approval.CreatedDate:dd-MM-yyyy}/{storageFileName}.pdf";

                if (!Directory.Exists(pathBase))
                {
                    Directory.CreateDirectory(pathBase);
                }

                try
                {
                    if (!string.IsNullOrEmpty(approval.AbsolutePdfPath))
                    {
                        FileHelper.RemoveFileAsync(approval.AbsolutePdfPath);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to remove file: {ex.Message}");
                }

                approval.AbsolutePdfPath = $"{pathBase}/{storageFileName}.pdf";
                approval.URLPdf = baseUrl;

                document.SaveToFile(approval.AbsolutePdfPath, FileFormat.PDF);
                document.Close();
                document.Dispose();
            }

            if (approval.User != null && !string.IsNullOrEmpty(approval.User.SignImgageUrl))
            {
                string pathBase = Path.GetFullPath(Path.Combine(
                _environment.WebRootPath,
                    $"{_configuration["Media:DOCUMENT_FILE"]}",
                    $"{approval.CreatedDate:dd-MM-yyyy}"
                ));
                string storageFileName = $"{DateTime.Now:yyyyMMddHHmmss}";

                try
                {
                    using HttpClient client = new HttpClient();
                    byte[] bHinhAnhChuKy;
                    byte[]? bDataFile = await client.GetByteArrayAsync(approval.URLPdf);

                    string positionSign = "<<SignPrepare>>";
                    try
                    {
                        bHinhAnhChuKy = await client.GetByteArrayAsync(approval.User.SignImgageUrl);
                        bDataFile = await NewSign(pdfFile: bDataFile,
                                                    byteHinhAnhChuKy: bHinhAnhChuKy,
                                                    signUserFullName: $"{approval.User.FirstName} {approval.User.LastName}",
                                                    position: positionSign,
                                                    apiId: approval.User.SignKey ?? "fb9b26c024d4410db2d0a5caa53c13d8",
                                                    secret: approval.User.SignSecrect ?? "l6g4arrbkX+twUzitcZvHiOivPcBmcdnufjM0IRh",
                                                    width: widthOfDigiSignVal,
                                                    height: heightOfDigiSignVal,
                                                    signType: signTypeVal);
                        if (bDataFile == null)
                        {
                            var bImageAppend = AddImageToPdf(approval.AbsolutePdfPath, positionSign, bHinhAnhChuKy, height: heightOfSignVal);
                            if (bImageAppend != null)
                            {
                                bDataFile = bImageAppend;
                                await File.WriteAllBytesAsync(approval.AbsolutePdfPath, bDataFile);
                            }
                        }
                        else
                        {
                            var hit = PdfPigSignLocator.Find(bDataFile, positionSign);
                            if (hit != null && hit.Page > 0 && (hit.X > 0 || hit.Y > 0))
                            {
                                var bImageAppend = AddImageToPdf(approval.AbsolutePdfPath, positionSign, bHinhAnhChuKy, height: heightOfSignVal);
                                if (bImageAppend != null)
                                {
                                    bDataFile = bImageAppend;
                                    await File.WriteAllBytesAsync(approval.AbsolutePdfPath, bDataFile);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);

                        var bSignTextAppend = AddImageToPdf(approval.AbsolutePdfPath, positionSign, string.Empty, height: heightOfSignVal);
                        if (bSignTextAppend != null)
                        {
                            bDataFile = bSignTextAppend;
                            await File.WriteAllBytesAsync(approval.AbsolutePdfPath, bDataFile);
                        }
                    }

                    if (bDataFile == null)
                    {
                        throw new ArgumentNullException("Có lỗi trong quá trình ký duyệt ! Vui lòng liên hệ CSKH");
                    }

                    storageFileName = storageFileName.ToNormalChar("-");

                    try
                    {
                        if (!string.IsNullOrEmpty(approval.AbsolutePdfPath))
                        {
                            FileHelper.RemoveFileAsync(approval.AbsolutePdfPath);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Failed to remove file: {ex.Message}");
                    }

                    string baseUrl = $"{_configuration["Media:BASE_DOCUMENT_FILE_URL"]}/{approval.CreatedDate:dd-MM-yyyy}/{storageFileName}.pdf";

                    approval.AbsolutePdfPath = $"{pathBase}/{storageFileName}.pdf";
                    approval.URLPdf = baseUrl;
                    await File.WriteAllBytesAsync(approval.AbsolutePdfPath, bDataFile);
                }
                catch (ArgumentNullException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            var signers = selectedSigners.Where(c => c.UserId == signerId || signerId == Guid.Empty || isCeateNew).OrderBy(x => x.Index);
            if (signers != null && signers.Any())
            {
                string pathBase = Path.GetFullPath(Path.Combine(
                _environment.WebRootPath,
                    $"{_configuration["Media:DOCUMENT_FILE"]}",
                    $"{approval.CreatedDate:dd-MM-yyyy}"
                ));
                string storageFileName = $"{DateTime.Now:yyyyMMddHHmmss}";

                try
                {
                    using HttpClient client = new HttpClient();
                    byte[] bHinhAnhChuKy;
                    byte[]? bDataFile = await client.GetByteArrayAsync(approval.URLPdf);

                    foreach (var signer in signers)
                    {
                        if (signer.User != null)
                        {
                            storageFileName += $"_{signer.User.FirstName} {signer.User.LastName}";
                            string positionSign = $"<<DS{signer.Index:00}>>";
                            string positionNote = $"<<NT{signer.Index:00}>>";

                            if (signer.Status == Core.Enum.ApproverAction.Approve)
                            {
                                if (signer.IsDigSign)
                                {
                                    if (!string.IsNullOrEmpty(signer.User.SignImgageUrl))
                                    {
                                        try
                                        {
                                            bHinhAnhChuKy = await client.GetByteArrayAsync(signer.User.SignImgageUrl);

                                            if (bDataFile == null)
                                            {
                                                throw new ArgumentNullException("Có lỗi trong quá trình ký duyệt ! Vui lòng liên hệ CSKH");
                                            }

                                            bDataFile = await NewSign(pdfFile: bDataFile,
                                                                byteHinhAnhChuKy: bHinhAnhChuKy,
                                                                signUserFullName: $"{signer.User.FirstName} {signer.User.LastName}",
                                                                position: positionSign,
                                                                apiId: signer.User.SignKey ?? "fb9b26c024d4410db2d0a5caa53c13d8",
                                                                secret: signer.User.SignSecrect ?? "l6g4arrbkX+twUzitcZvHiOivPcBmcdnufjM0IRh",
                                                                width: widthOfDigiSignVal,
                                                                height: heightOfDigiSignVal,
                                                                signType: signTypeVal);

                                            if (bDataFile != null)
                                            {
                                                await File.WriteAllBytesAsync(approval.AbsolutePdfPath, bDataFile);
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            Console.WriteLine(ex.Message);
                                            try
                                            {
                                                bHinhAnhChuKy = await client.GetByteArrayAsync(signer.User.SignImgageUrl);
                                                var bImageAppend = AddImageToPdf(approval.AbsolutePdfPath, positionSign, bHinhAnhChuKy, height: heightOfSignVal);
                                                if (bImageAppend != null)
                                                {
                                                    bDataFile = bImageAppend;
                                                    await File.WriteAllBytesAsync(approval.AbsolutePdfPath, bDataFile);
                                                }
                                            }
                                            catch (Exception ex2)
                                            {
                                                Console.WriteLine(ex2.Message);

                                                var bSignTextAppend = AddImageToPdf(approval.AbsolutePdfPath, positionSign, string.Empty, height: heightOfSignVal);
                                                if (bSignTextAppend != null)
                                                {
                                                    bDataFile = bSignTextAppend;
                                                    await File.WriteAllBytesAsync(approval.AbsolutePdfPath, bDataFile);
                                                }
                                            }
                                        }
                                    }
                                }
                                else if (!string.IsNullOrEmpty(signer.User.SignImgageUrl))
                                {
                                    try
                                    {
                                        bHinhAnhChuKy = await client.GetByteArrayAsync(signer.User.SignImgageUrl);
                                        var bImageAppend = AddImageToPdf(approval.AbsolutePdfPath, positionSign, bHinhAnhChuKy, height: heightOfSignVal);
                                        if (bImageAppend != null)
                                        {
                                            bDataFile = bImageAppend;
                                            await File.WriteAllBytesAsync(approval.AbsolutePdfPath, bDataFile);
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine(ex.Message);

                                        var bSignTextAppend = AddImageToPdf(approval.AbsolutePdfPath, positionSign, string.Empty, height: heightOfSignVal);
                                        if (bSignTextAppend != null)
                                        {
                                            bDataFile = bSignTextAppend;
                                            await File.WriteAllBytesAsync(approval.AbsolutePdfPath, bDataFile);
                                        }
                                    }
                                }

                                var bTextAppend = AddImageToPdf(approval.AbsolutePdfPath, positionNote, signer.Note ?? string.Empty, height: heightOfSignVal);
                                if (bTextAppend != null)
                                {
                                    bDataFile = bTextAppend;
                                    await File.WriteAllBytesAsync(approval.AbsolutePdfPath, bDataFile);
                                }
                            }
                        }
                    }

                    if (bDataFile == null)
                    {
                        throw new ArgumentNullException("Có lỗi trong quá trình ký duyệt ! Vui lòng liên hệ CSKH");
                    }

                    storageFileName = storageFileName.ToNormalChar("-");

                    try
                    {
                        if (!string.IsNullOrEmpty(approval.AbsolutePdfPath))
                        {
                            FileHelper.RemoveFileAsync(approval.AbsolutePdfPath);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Failed to remove file: {ex.Message}");
                    }

                    string baseUrl = $"{_configuration["Media:BASE_DOCUMENT_FILE_URL"]}/{approval.CreatedDate:dd-MM-yyyy}/{storageFileName}.pdf";

                    approval.AbsolutePdfPath = $"{pathBase}/{storageFileName}.pdf";
                    approval.URLPdf = baseUrl;
                    await File.WriteAllBytesAsync(approval.AbsolutePdfPath, bDataFile);
                }
                catch (ArgumentNullException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            return approval;
        }

        async Task<byte[]?> NewSign(byte[] pdfFile, byte[] byteHinhAnhChuKy, string position, string signUserFullName, string apiId, string secret, int width = 120, int height = 60, int signType = 2)
        {
            SignTextV2 signClass = new SignTextV2(apiId, secret, $"{_configuration["SignConfig:Server"] ?? "http://hsm.3asoft.vn"}");
            var base64SignImg = byteHinhAnhChuKy != null ? Convert.ToBase64String(byteHinhAnhChuKy) : null;

            var hit = PdfPigSignLocator.Find(pdfFile, position);
            var reqSign = new PdfSignRequest()
            {
                base64pdf = Convert.ToBase64String(pdfFile),
                hashalg = "SHA256",
                typesignature = base64SignImg != null ? signType : 1,
                textout = signUserFullName,
                base64image = base64SignImg,
                base64SignImage = base64SignImg,

                signaturename = position,

                xpoint = (int)(hit?.X - 5 ?? 0),
                ypoint = (int)(hit?.Y - 30 ?? 0),
                pagesign = hit?.Page ?? 0,

                TextLocationIdentifier = hit != null ? position : null,

                width = width,
                height = height,
                AppendDateSign = true,
                DateFormatString = "dd/MM/yyyy HH:mm:ss",
                FontSize = 9f
            };
            var dataSigned = await signClass.Signature(reqSign);



            //SignClass.SignText signClass = new SignClass.SignText(apiId, secret, $"{_configuration["SignConfig:Server"] ?? "https://sign-hn10.vin-hsm.com"}");
            //var dataSigned = signClass.SignTextLocationCustomizeV2(new SignPdfInput()
            //{
            //    datapdf = pdfFile,
            //    //condau = File.ReadAllBytes("image/condau.png"),
            //    chukytuoi = byteHinhAnhChuKy,
            //    signaturename = Guid.NewGuid().ToString(),
            //    // chucvu = "PGS TS BS",
            //    nguoiky = signUserFullName,
            //    fontsize = 9,
            //    fontcolor = "#002f7a",
            //    padtop = 0,
            //    width = width,
            //    height = height,
            //    pagesign = -1,
            //    typesignature = 3,
            //    hashalg = "SHA-256",
            //    textsign = position
            //}, xOffset: -60, yOffset: 42); // x : lùi về trái  , y : di chuyển lên trên

            return dataSigned;
        }

        byte[]? AddImageToPdf(string pdfFile, string textSearch, object newValue, float height = 40)
        {
            // Tìm vị trí văn bản bằng PdfPig
            var textLocation = FindTextLocation(pdfFile, textSearch);
            if (textLocation == null)
            {
                Console.WriteLine($"Không tìm thấy '{textSearch}' trong PDF.");
                return null;
            }

            // Mở và chỉnh sửa PDF bằng PDFsharp
            using (PdfSharp.Pdf.PdfDocument document = PdfReader.Open(pdfFile, PdfDocumentOpenMode.Modify))
            {
                if (textLocation == null)
                {
                    return null;
                }

                PdfPage page = document.Pages[textLocation.Value.PageNumber - 1]; // Trang bắt đầu từ 1 trong PdfPig, 0 trong PDFsharp

                // Tạo đối tượng XGraphics để vẽ trực tiếp lên trang
                using (XGraphics gfx = XGraphics.FromPdfPage(page))
                {
                    XImage image;
                    try
                    {
                        if (newValue is byte[] signImage)
                        {
                            // Draw white rectangle to cover original text, centered
                            float rectX = textLocation.Value.X - 10;
                            float rectY = textLocation.Value.Y - 5;
                            gfx.DrawRectangle(XBrushes.White, rectX, rectY, textLocation.Value.Width + 20, textLocation.Value.Height + 10);

                            using (var memoryStream = new MemoryStream(signImage))
                            {
                                using (var tempStream = new MemoryStream())
                                {
                                    memoryStream.CopyTo(tempStream);
                                    tempStream.Position = 0; // Reset vị trí về đầu
                                    image = XImage.FromStream(tempStream);
                                }
                            }

                            float scale = image.PixelHeight / height;
                            double calHeight = image.PixelHeight / scale;
                            double calWidth = image.PixelWidth / scale;

                            // Calculate x and y coordinates to center the image
                            float textCenterX = textLocation.Value.X + textLocation.Value.Width / 2;
                            float textCenterY = textLocation.Value.Y + textLocation.Value.Height / 2;
                            float imageX = textCenterX - (float)(calWidth / 2);
                            float imageY = textCenterY - (float)(calHeight / 2);

                            gfx.DrawImage(image, imageX, imageY, calWidth, calHeight);
                        }
                        else if (newValue is string noteValue)
                        {
                            gfx.DrawRectangle(XBrushes.White, textLocation.Value.X, textLocation.Value.Y - 5, textLocation.Value.Width + 10, textLocation.Value.Height + 10);

                            XFont font = new XFont("Times New Roman", 12);
                            gfx.DrawString(noteValue, font, XBrushes.Black, new XPoint(textLocation.Value.X, textLocation.Value.Y + 5));
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Lỗi khi thêm hình ảnh: {ex.Message}");
                    }
                }

                // Lưu file PDF đã chỉnh sửa
                using (var ms = new MemoryStream())
                {
                    // Lưu PdfDocument vào MemoryStream
                    document.Save(ms, false); // Tham số false để không đóng document
                                              // Chuyển MemoryStream thành byte[]
                    return ms.ToArray();
                }
            }
        }

        (float X, float Y, float Width, float Height, int PageNumber)? FindTextLocation(string pdfPath, string searchText)
        {
            using (var document = UglyToad.PdfPig.PdfDocument.Open(pdfPath))
            {
                foreach (var page in document.GetPages())
                {
                    var words = page.GetWords();
                    foreach (var word in words)
                    {
                        if (word.Text.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                        {
                            var bounds = word.BoundingBox;
                            float pageHeight = (float)page.Height;
                            float x = (float)bounds.Left;
                            float y = pageHeight - (float)bounds.Top; // Đảo ngược y để khớp với PDFsharp
                            float width = (float)bounds.Width;
                            float height = (float)bounds.Height;

                            return (x, y, width, height, page.Number);
                        }
                    }
                }
            }
            return null;
        }
        #endregion
    }
}
