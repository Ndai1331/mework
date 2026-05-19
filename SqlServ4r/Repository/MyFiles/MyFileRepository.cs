using Contract.MyFiles;
using Domain.FileFolders;
using Domain.MyFiles;
using JetBrains.Annotations;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.MyFiles
{
    public class MyFileRepository
        : GenericRepository<MyFile, Guid>,
            IMyFileRepository,
            ITransientDependency
    {
        public MyFileRepository([NotNull] DreamContext context)
            : base(context) { }

        public async Task<List<MyFileWithNavProperties>> GetMyFiles(MyFileFilter filter)
        {
            try
            {
                var folderIds = new List<Guid?>();
                if (filter.DocumentFolderId.HasValue)
                {
                    var result = await GetChildFolderIdAsync(filter.DocumentFolderId.Value);
                    folderIds = result.Cast<Guid?>().ToList();
                    folderIds.Add(filter.DocumentFolderId.Value);
                }

                var query =
                    from myFile in _context.MyFiles
                    join file in _context
                        .DocumentFiles.Where(x => !x.IsDeleted)
                        .OrderByDescending(x => x.CreationDate)
                        .WhereIf(
                            filter.StartDay.HasValue && filter.EndDay.HasValue,
                            x => x.CreationDate >= filter.StartDay && x.CreationDate <= filter.EndDay
                        )
                        .WhereIf(folderIds.Count > 0, x => folderIds.Contains(x.DocumentFolderId))
                        .WhereIf(
                            !filter.Text.IsNullOrWhiteSpace(),
                            x => x.Name.Contains(filter.Text) || x.Code.Contains(filter.Text)
                        )
                        .WhereIf(filter.FileTypeId.HasValue, x => x.DocumentTypeId == filter.FileTypeId)
                        .WhereIf(filter.IsSentSign.HasValue, x => x.SentSign == filter.IsSentSign)
                        .WhereIf(
                            filter.IsReceiverSign.HasValue,
                            x =>
                                x.SigningFiles != null
                                && x.SigningFiles.Any(u =>
                                    u.IsReceiverSign != null && u.IsReceiverSign.Value
                                ) == filter.IsReceiverSign
                        )
                        .WhereIf(
                            filter.IssuingAgencyId.HasValue,
                            x => x.IssuingAgency.Id == filter.IssuingAgencyId
                        )
                        on myFile.DocumentFileId equals file.Id

                    select new MyFileWithNavProperties
                    {
                        Id = myFile.Id,
                        File = file,
                        IsReceiverSign = file.SigningFiles.Any(x =>
                            x.IsReceiverSign != null && x.IsReceiverSign.Value
                        ),
                        DocumentType = file.DocumentType,
                        IssuingAgency = file.IssuingAgency,
                        SigningFiles = file.SigningFiles,
                    };

                return await query.ToListAsync();
            }catch
            (Exception ex)
            {
                Console.Write(ex.Message);
                return null;
            }
           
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
