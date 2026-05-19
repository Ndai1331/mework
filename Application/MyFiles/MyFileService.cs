using System.Net;
using Contract.DocumentFiles;
using Contract.MyFiles;
using Contract.SigningFiles;
using Core.Const;
using Core.Enum;
using Core.Exceptions;
using Core.Helper;
using Domain.Comments;
using Domain.DocumentFiles;
using Domain.Identity.Users;
using Domain.MyFiles;
using Domain.Notifications;
using Domain.SigningFiles;
using Domain.TemplateSignFiles;
using Domain.UserTemplateSignFiles;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using SqlServ4r.Repository.Comments;
using SqlServ4r.Repository.FileDocuments;
using SqlServ4r.Repository.MyFiles;
using SqlServ4r.Repository.Notifications;
using SqlServ4r.Repository.SendingFiles;
using SqlServ4r.Repository.SigningFiles;
using SqlServ4r.Repository.TemplateSignFiles;
using SqlServ4r.Repository.Users;
using SqlServ4r.Repository.UserTemplateSignFiles;
using Volo.Abp.DependencyInjection;

namespace Application.MyFiles
{
    public class MyFileService : ServiceBase, IMyFileService, ITransientDependency
    {
        private readonly DocumentFileRepository _documentFileRepository;
        private readonly MyFileRepository _myFileRepository;
        private readonly SendingFileRepository _sendingFileRepository;
        private readonly IConfiguration _configuration;
        private readonly UserManager<User> _userManager;
        private readonly NotificationRepository _notificationRepository;
        private readonly CommentRepository _commentRepository;
        private readonly UserRepository _userRepository;
        private readonly SigningFileRepository _signFileRepository;
        private readonly UserTemplateSignFileRepository _userTemplateSignFileRepository;

        public MyFileService(
            UserTemplateSignFileRepository userTemplateSignFileRepository,
            DocumentFileRepository documentFileRepository,
            SigningFileRepository signFileRepository,
            MyFileRepository myFileRepository,
            UserManager<User> userManager,
            SendingFileRepository sendingFileRepository,
            NotificationRepository notificationRepository,
            CommentRepository commentRepository,
            UserRepository userRepository,
            IConfiguration configuration
        )
        {
            _userTemplateSignFileRepository = userTemplateSignFileRepository;
            _documentFileRepository = documentFileRepository;
            _signFileRepository = signFileRepository;
            _myFileRepository = myFileRepository;
            _userManager = userManager;
            _sendingFileRepository = sendingFileRepository;
            _notificationRepository = notificationRepository;
            _commentRepository = commentRepository;
            _userRepository = userRepository;
            _configuration = configuration;
        }

        public async Task<List<MyFileWithNavPropertiesDto>> GetListWithNavPropertiesAsync(
            MyFileFilter filter
        )
        {
            try
            {
                var filesWithNavProperties = await _myFileRepository.GetMyFiles(filter);
                var result = ObjectMapper.Map<
                    List<MyFileWithNavProperties>,
                    List<MyFileWithNavPropertiesDto>
                >(filesWithNavProperties);
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<List<MyFileDto>> GetListAsync()
        {
            var files = await _myFileRepository.ToListAsync();

            return ObjectMapper.Map<List<MyFile>, List<MyFileDto>>(files);
            ;
        }

        public async Task<MyFileDto> GetAsync(Guid id)
        {
            var item = await _myFileRepository.GetAsync(x => x.Id == id);
            if (item is null)
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            var data = ObjectMapper.Map<MyFile, MyFileDto>(item);
            return data;
        }

        public async Task<MyFileDto> CreateAsync(CreateUpdateMyFileDto input)
        {
            try
            {
                var storageCode = _configuration["DocumentFile:StorageCode"];
                var user = await _userManager.FindByNameAsync(input.CreatedByUserName);

                //create document file
                var documentFile = ObjectMapper.Map<CreateUpdateMyFileDto, DocumentFile>(input);
                documentFile.StorageCode = GetStorageCodeFromConfigCode(storageCode);
                documentFile.CreatedBy = user.Id;
                await _documentFileRepository.AddAsync(documentFile);

                //map to myfile
                MyFile myFile = new MyFile()
                {
                    TemplateSignFileId = input.TemplateSignFileId,
                    DocumentFile = documentFile,
                    DocumentFileId = documentFile.Id
                };

                await _myFileRepository.AddAsync(myFile);

                if(input.TemplateSignFileId != null &&
                    input.TemplateSignFileId.HasValue)
                {
                    var userTemplate = await _userTemplateSignFileRepository.
                        GetListAsync(x => x.TemplateId == input.TemplateSignFileId);

                    var sendSign = await SendFileToSign(userTemplate,
                        documentFile, user.Id);
                }


                return ObjectMapper.Map<MyFile, MyFileDto>(myFile);
            }
            catch (Exception ex)
            {
                return null;
            }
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

        public async Task<MyFileDto> UpdateAsync(CreateUpdateMyFileDto input, Guid id)
        {
            var item = await _myFileRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (item is null)
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);

            var file = ObjectMapper.Map(input, item);
            await _myFileRepository.UpdateAsync(file);

            var user = await _userRepository.FirstOrDefaultAsync(x => x.Id == input.IsModify);

            await _commentRepository.AddAsync(
                new Comment()
                {
                    Content =
                        $"[Api.MyFile.Update]:{user.FirstName} {user.LastName} [AtDay] {DateTime.Now}",
                    ContentType = CommentContentType.System,
                    DestinationId = id,
                    CreatedBy = input.CreatedBy.Value
                }
            );

            return ObjectMapper.Map<MyFile, MyFileDto>(file);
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

            var file = await _documentFileRepository.GetAsync(x => x.Id == request.FileId);
            file.SentSign = false;
            await _documentFileRepository.UpdateAsync(file);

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
            var item = await _myFileRepository.FirstOrDefaultAsync(x => x.Id == id);
            if (item is null)
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            item.DocumentFile.DownloadCount += 1;
            await _myFileRepository.UpdateAsync(item);
        }

        public async Task UpdatePrintCountAsync(Guid id)
        {
            var item = await _myFileRepository.FirstOrDefaultAsync(x => x.Id == id);
            if (item is null)
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            item.DocumentFile.PrintCount += 1;
            await _myFileRepository.UpdateAsync(item);
        }



        private async Task<bool> SendFileToSign(
           List<UserTemplateSignFile> requests,
           DocumentFile file,
           Guid senderId
       )
        {
            List<Guid> listGuidUser = new List<Guid>();
            List<Notification> notifications = new List<Notification>();
            List<SigningFile> signFiles = new List<SigningFile>();
            try
            {
                foreach (var request in requests.OrderBy(x => x.Order))
                {
                    signFiles.Add(
                        new SigningFile()
                        {
                            FileId = file.Id,
                            SentDate = DateTime.Now,
                            ReceiverId = request.SignUserId.Value,
                            SenderId = senderId,
                            Order = request.Order,
                            X = request.X,
                            Y = request.Y,
                            PageNumberSign = request.PageNumberSign,
                        }
                    );

                    notifications.Add(
                        new Notification()
                        {
                            Status = false,
                            ReceiverId = request.SignUserId.Value,
                            DestinationCode = file.Id,
                            Type = Core.Enum.NotificationType.Sign, //trinh ky
                            Title = $"[Api.DocumentSignFile.Notification]:{file?.Code}"
                        }
                    );
                }
                await _signFileRepository.AddRangeAsync(signFiles);
                await _notificationRepository.AddRangeAsync(notifications);
                file.WaittingSign = true;
                file.SentSign = true;
                await _documentFileRepository.UpdateAsync(file);

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
