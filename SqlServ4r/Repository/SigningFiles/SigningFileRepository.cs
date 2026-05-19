using Contract;
using Contract.SigningFiles;
using Domain.FileFolders;
using Domain.SigningFiles;
using JetBrains.Annotations;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.SigningFiles
{
    public class SigningFileRepository : GenericRepository<SigningFile, Guid>, ITransientDependency
    {
        public SigningFileRepository([NotNull] DreamContext context)
            : base(context) { }

        public async Task<ApiResponseBase<SigningFileResponseDto>> GetListWithNavigationProperties(
            SignFileFilterPagingDto? paging = null
        )
        {
            ApiResponseBase<SigningFileResponseDto> datas =
                new ApiResponseBase<SigningFileResponseDto>()
                {
                    Data = new SigningFileResponseDto(),
                };
            var folderIds = new List<Guid?>();
            if (paging.DocumentFolderId.HasValue)
            {
                var result = await GetChildFolderIdAsync(paging.DocumentFolderId.Value);
                folderIds = result.Cast<Guid?>().ToList();
                folderIds.Add(paging.DocumentFolderId.Value);
            }
            var query =
                from signDatas in _context
                    .SigningFiles.Where(x => x.ReceiverId == paging.UserId)
                    .WhereIf(
                        paging.StartDay.HasValue && paging.EndDay.HasValue,
                        x => x.SentDate >= paging.StartDay && x.SentDate <= paging.EndDay
                    )
                join file in _context
                    .DocumentFiles.Where(x => !x.IsDeleted)
                    .OrderByDescending(x => x.CreationDate)
                    .WhereIf(folderIds.Count > 0, x => folderIds.Contains(x.DocumentFolderId))
                    .WhereIf(
                        !paging.Text.IsNullOrWhiteSpace(),
                        x => x.Name.Contains(paging.Text) || x.Code.Contains(paging.Text)
                    )
                    .WhereIf(paging.FileTypeId.HasValue, x => x.DocumentTypeId == paging.FileTypeId)
                    .WhereIf(
                        paging.IsSigned.HasValue,
                        x =>
                            x.SigningFiles != null
                            && x.SigningFiles.Any(u =>
                                u.IsReceiverSign != null && u.IsReceiverSign.Value
                            ) == paging.IsSigned
                    )
                    .WhereIf(
                        paging.IssuingAgencyId.HasValue,
                        x => x.IssuingAgency.Id == paging.IssuingAgencyId
                    )
                    on signDatas.FileId equals file.Id

                select new SigningFileDto
                {
                    Id = signDatas.Id,
                    SenderId = signDatas.SenderId,
                    SenderFullName =
                        signDatas.SenderUser.FirstName + " " + signDatas.SenderUser.LastName,
                    ReceiverId = signDatas.ReceiverId,
                    FileId = signDatas.FileId,
                    FileUrl = signDatas.FileUrl,
                    Name = signDatas.DocumentFile.Name,
                    FileName = signDatas.DocumentFile.FileName,
                    FileCode = signDatas.DocumentFile.Code,
                    SentDate = signDatas.SentDate,
                    IsReceiverSign = signDatas.IsReceiverSign,
                    X = signDatas.X,
                    Y = signDatas.Y,
                    PageNumberSign = signDatas.PageNumberSign,
                    Order = signDatas.Order,
                    ListSign = _context
                        .SigningFiles.Where(x => x.FileId == signDatas.FileId)
                        .Select(x => new KeyValuePair<int, bool?>(x.Order, x.IsReceiverSign))
                        .ToList(),
                    FileTypeId = signDatas.DocumentFile.DocumentType.Id,
                    FileTypeName = signDatas.DocumentFile.DocumentType.Name,
                    IssuingAgencyId = signDatas.DocumentFile.IssuingAgency.Id,
                    IssuingAgencyName = signDatas.DocumentFile.IssuingAgency.Name,
                    FileFolderId = signDatas.DocumentFile.FileFolder.Id,
                    FileFolderName = signDatas.DocumentFile.FileFolder.Name,
                };

            datas.Data.TotalItem = query.Count();

            if (paging != null && paging.Take > 0)
            {
                datas.Data.Result = await query.Skip(paging.Skip).Take(paging.Take).ToListAsync();
            }
            else
            {
                datas.Data.Result = await query.ToListAsync();
            }

            return datas;
        }

        public async Task<List<SigningFileDto>> GetListWithFileID(Guid id)
        {
            List<SigningFileDto> datas = await (
                from signDatas in _context.SigningFiles.Where(x => x.FileId == id)
                join file in _context
                    .DocumentFiles.Where(x => !x.IsDeleted)
                    .OrderByDescending(x => x.CreationDate)
                    on signDatas.FileId equals file.Id

                join receiver in _context.Users on signDatas.ReceiverId equals receiver.Id
                join sender in _context.Users on signDatas.SenderId equals sender.Id

                select new SigningFileDto
                {
                    Id = signDatas.Id,
                    SenderId = sender.Id,
                    SenderFullName = sender.FirstName + " " + sender.LastName,
                    ReceiverId = receiver.Id,
                    ReceiverFullName = receiver.FirstName + " " + receiver.LastName,

                    SignedDate = signDatas.SignedDate,
                    FileId = signDatas.FileId,
                    FileUrl = signDatas.FileUrl,
                    Name = signDatas.DocumentFile.Name,
                    FileName = signDatas.DocumentFile.FileName,
                    FileCode = signDatas.DocumentFile.Code,
                    SentDate = signDatas.SentDate,
                    IsReceiverSign = signDatas.IsReceiverSign,
                    X = signDatas.X,
                    Y = signDatas.Y,
                    PageNumberSign = signDatas.PageNumberSign,
                    Order = signDatas.Order,
                    ListSign = _context
                        .SigningFiles.Where(x => x.FileId == signDatas.FileId)
                        .Select(x => new KeyValuePair<int, bool?>(x.Order, x.IsReceiverSign))
                        .ToList(),
                    FileTypeId = signDatas.DocumentFile.DocumentType.Id,
                    FileTypeName = signDatas.DocumentFile.DocumentType.Name,
                    IssuingAgencyId = signDatas.DocumentFile.IssuingAgency.Id,
                    IssuingAgencyName = signDatas.DocumentFile.IssuingAgency.Name,
                    FileFolderId = signDatas.DocumentFile.FileFolder.Id,
                    FileFolderName = signDatas.DocumentFile.FileFolder.Name,
                }
            ).ToListAsync();
            return datas;
        }

        private async Task<List<Guid>> GetChildFolderIdAsync(Guid parentID)
        {
            var folders = await _context.FileFolders.AsNoTracking().ToListAsync();
            var childIds = new List<Guid>();
            childIds = HandleRecursiveChildFolderId(parentID, childIds, folders);
            return childIds;
        }

        private List<Guid> HandleRecursiveChildFolderId(
            Guid parentId,
            List<Guid> ChildFolderIds,
            List<FileFolder> folders
        )
        {
            var childIds = folders.Where(x => x.ParentCode == parentId).Select(x => x.Id);
            ChildFolderIds.AddRange(childIds);
            foreach (var item in childIds)
            {
                HandleRecursiveChildFolderId(item, ChildFolderIds, folders);
            }

            return ChildFolderIds;
        }
    }
}
