using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Contract.DocumentFiles;
using Contract.SendingFiles;
using Core.Const;
using Core.Enum;
using Core.Exceptions;
using Core.Helper;
using Domain.Comments;
using Domain.DocumentFiles;
using Domain.Identity.Users;
using Domain.SendingFiles;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using SqlServ4r.Repository.Comments;
using SqlServ4r.Repository.FileDocuments;
using SqlServ4r.Repository.Notifications;
using SqlServ4r.Repository.SendingFiles;
using SqlServ4r.Repository.SigningFiles;
using SqlServ4r.Repository.Users;
using Volo.Abp.DependencyInjection;

namespace Application.DocumentFiles
{
    public class DocumentFileService : ServiceBase, IDocumentFileService, ITransientDependency
    {
        private readonly DocumentFileRepository _documentFileRepository;
        private readonly SendingFileRepository _sendingFileRepository;
        private readonly IConfiguration _configuration;
        private readonly UserManager<User> _userManager;
        private readonly NotificationRepository _notificationRepository;
        private readonly CommentRepository _commentRepository;
        private readonly UserRepository _userRepository;
        private readonly SigningFileRepository _signFileRepository;

        public DocumentFileService(
            SigningFileRepository signFileRepository,
            DocumentFileRepository documentFileRepository,
            UserManager<User> userManager,
            SendingFileRepository sendingFileRepository,
            NotificationRepository notificationRepository,
            CommentRepository commentRepository,
            UserRepository userRepository,
            IConfiguration configuration
        )
        {
            _signFileRepository = signFileRepository;
            _documentFileRepository = documentFileRepository;
            _userManager = userManager;
            _sendingFileRepository = sendingFileRepository;
            _notificationRepository = notificationRepository;
            _commentRepository = commentRepository;
            _userRepository = userRepository;
            _configuration = configuration;
        }

        public async Task<List<DocumentFileWithNavPropertiesDto>> GetListWithNavPropertiesAsync(
            DocumentFileFilter filter
        )
        {
            var filesWithNavProperties = await _documentFileRepository.GetFilesWithNavProperties(
                filter
            );

            return ObjectMapper.Map<
                List<DocumentFileWithNavProperties>,
                List<DocumentFileWithNavPropertiesDto>
            >(filesWithNavProperties);
        }

        public async Task<List<DocumentFileDto>> GetListAsync()
        {
            var files = await _documentFileRepository.ToListAsync();

            return ObjectMapper.Map<List<DocumentFile>, List<DocumentFileDto>>(files);
            ;
        }

        public async Task<List<DocumentFileWithNavPropertiesDto>> GetSharedListWithMeAsync(
            DocumentFileFilter filter
        )
        {
            var files = await _documentFileRepository.GetSharedFilesWithNavProperties(filter);
            return ObjectMapper.Map<
                List<DocumentFileWithNavProperties>,
                List<DocumentFileWithNavPropertiesDto>
            >(files);
        }

        public async Task<DocumentFileDto> GetAsync(Guid id)
        {
            var item = await _documentFileRepository.GetAsync(x => x.Id == id);
            var itemSigns = await _signFileRepository.GetListWithFileID(id);
            var sendingFiles = await _sendingFileRepository.GetListAsync(x => x.FileId == id);
            if (item is null)
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            var data = ObjectMapper.Map<DocumentFile, DocumentFileDto>(item);
            if (sendingFiles is not null && sendingFiles.Count > 0)
                data.SendingFiles = ObjectMapper.Map<List<SendingFile>, List<SendingFileDto>>(sendingFiles);

            if (itemSigns != null && itemSigns.Count > 0)
            {
                var itemSignValue = itemSigns
                    .OrderByDescending(x => x.Order)
                    .FirstOrDefault(x => x.IsReceiverSign.HasValue && x.IsReceiverSign.Value);

                string signUrl = itemSignValue != null ? itemSignValue.FileUrl : "";
                var itemSign = itemSigns
                    .OrderBy(x => x.Order)
                    .FirstOrDefault(x =>
                        !x.IsReceiverSign.HasValue
                        || (x.IsReceiverSign.HasValue && !x.IsReceiverSign.Value)
                    );
                data.SignedHistories = itemSigns
                    .Where(x => x.IsReceiverSign != null && x.IsReceiverSign.Value)
                    .OrderByDescending(x => x.Order)
                    .Select(x => new HistorySignFile()
                    {
                        Id = x.Id,
                        ReceiverFullName = x.ReceiverFullName,
                        SignedDate = x.SignedDate
                    })
                    .ToList();

                data.SignURL = signUrl;
                data.URL = !string.IsNullOrEmpty(signUrl) ? signUrl : data.URL;
                data.GuidUserSignId = itemSign != null ? itemSign.ReceiverId : Guid.Empty;
                data.OrderSign = itemSign != null ? itemSign.Order : 0;
            }
            return data;
        }

        public async Task<DocumentFileDto> CreateAsync(CreateUpdateDocumentFileDto input)
        {
            var storageCode = _configuration["DocumentFile:StorageCode"];
            var user = await _userManager.FindByNameAsync(input.CreatedByUserName);
            var file = ObjectMapper.Map<CreateUpdateDocumentFileDto, DocumentFile>(input);

            //XÓA TỰ SINH CODE
            //file.StorageCode = GetStorageCodeFromConfigCode(storageCode);

            file.CreatedBy = user.Id;

            await _documentFileRepository.AddAsync(file);
            return ObjectMapper.Map<DocumentFile, DocumentFileDto>(file);
        }

        private string GetStorageCodeFromConfigCode(string configCode)
        {
            var tags = configCode.Split(new[] { '[', ']' });
            var storageCode = "";

            foreach (string item in tags)
            {
                if (!item.IsNullOrWhiteSpace())
                {
                    var ticket = item;
                    ticket = item.ToUpper();
                    switch (ticket)
                    {
                        case "YEAR":
                            {
                                storageCode += $"{DateTime.Now.Year}";
                                break;
                            }
                        case "MONTH":
                            {
                                storageCode += $"{DateTime.Now.Month}";
                                break;
                            }
                        case "DAY":
                            {
                                storageCode +=
                                    $"{DateTime.Now.Day}{DateTime.Now.Hour}{DateTime.Now.Millisecond}";
                                break;
                            }

                        case "RANDOMCODE":
                            {
                                storageCode += RandomCodeHelper.GenerateRandomCode(0, 10, 4);
                                break;
                            }
                        default:
                            {
                                storageCode += ticket;
                                break;
                            }
                    }
                }
            }

            return storageCode;
        }

        public async Task<DocumentFileDto> UpdateAsync(CreateUpdateDocumentFileDto input, Guid id)
        {
            var item = await _documentFileRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (item is null)
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);

            var file = ObjectMapper.Map(input, item);
            await _documentFileRepository.UpdateAsync(file);

            var user = await _userRepository.FirstOrDefaultAsync(x => x.Id == input.IsModify);

            await _commentRepository.AddAsync(
                new Comment()
                {
                    Content =
                        $"[Api.DocumentFile.Update]:{user.FirstName} {user.LastName} [AtDay] {DateTime.Now}",
                    ContentType = CommentContentType.System,
                    DestinationId = id,
                    CreatedBy = input.CreatedBy.Value
                }
            );

            return ObjectMapper.Map<DocumentFile, DocumentFileDto>(file);
        }


        public async Task<bool> UpdateUrlAsync(Guid id, string url)
        {
            try
            {
                var item = await _documentFileRepository.FirstOrDefaultAsync(x => x.Id == id);

                if (item is null)
                    throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);

                item.URL = url;
                await _documentFileRepository.UpdateAsync(item);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdatePdfUrlAsync(Guid id, string url)
        {
            try
            {
                var item = await _documentFileRepository.FirstOrDefaultAsync(x => x.Id == id);

                if (item is null)
                    throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);

                item.PDFURL = url;
                await _documentFileRepository.UpdateAsync(item);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            var item = await _documentFileRepository.FirstOrDefaultAsync(x => x.Id == id);
            if (item is null)
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            item.IsDeleted = true;
            await _documentFileRepository.UpdateAsync(item);
        }

        public async Task DeleteByOptionsAsync(SelectedDeletionRequestDto request)
        {
            if (request.Option == FileDeletionOption.File)
            {
                await DeleteAsync(request.FileId);
            }
            var sendingFiles = await _sendingFileRepository.GetListAsync(x =>
                x.FileId == request.FileId
            );

            var signingFiles = await _signFileRepository.GetListAsync(x =>
                x.FileId == request.FileId
            );

            var sendingFileIds = sendingFiles.Select(x => x.Id);
            var signingFileIds = signingFiles.Select(x => x.Id);
            var notifications = await _notificationRepository.GetListAsync(x =>
                sendingFileIds.Concat(signingFileIds).Contains(x.DestinationCode)
            );

            _signFileRepository.RemoveRange(signingFiles);
            _sendingFileRepository.RemoveRange(sendingFiles);
            _notificationRepository.RemoveRange(notifications);
        }

        public async Task UpdateDownloadCountAsync(Guid id)
        {
            var item = await _documentFileRepository.FirstOrDefaultAsync(x => x.Id == id);
            if (item is null)
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            item.DownloadCount += 1;
            await _documentFileRepository.UpdateAsync(item);
        }

        public async Task UpdatePrintCountAsync(Guid id)
        {
            var item = await _documentFileRepository.FirstOrDefaultAsync(x => x.Id == id);
            if (item is null)
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            item.PrintCount += 1;
            await _documentFileRepository.UpdateAsync(item);
        }
    }
}
