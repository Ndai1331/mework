using Contract.DocumentFiles;
using Contract.MeetingContents;
using Contract.Statistics;
using Contract.UnitStatistics;
using Contract.WorkSchedules;
using Domain.DocumentFiles;
using Domain.MeetingContents;
using Domain.WorkSchedules;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.FileDocuments;
using SqlServ4r.Repository.FileFolders;
using SqlServ4r.Repository.MeetingContents;
using SqlServ4r.Repository.Projects;
using SqlServ4r.Repository.SendingFiles;
using SqlServ4r.Repository.Signs.SignatureApprovals;
using SqlServ4r.Repository.WorkSchedules;
using Volo.Abp.DependencyInjection;

namespace Application.Statistics
{
    public class StatisticsService : ServiceBase, IStatisticsService, ITransientDependency
    {
        private readonly FileFolderRepository _fileFolderRepository;
        private readonly SendingFileRepository _sendingFileRepository;
        private readonly WorkScheduleRepository _workScheduleRepository;
        private readonly MeetingContentRepository _meetingContentRepository;
        private readonly DocumentFileRepository _documentFileRepository;
        private readonly ProjectRepository _projectRepository;
        private readonly SignatureApprovalRepository _signatureApprovalRepository;

        public StatisticsService(
            FileFolderRepository fileFolderRepository,
            SendingFileRepository sendingFileRepository,
            WorkScheduleRepository workScheduleRepository,
            MeetingContentRepository meetingContentRepository,
            DocumentFileRepository documentFileRepository,
            ProjectRepository projectRepository,
            SignatureApprovalRepository signatureApprovalRepository
        )
        {
            _fileFolderRepository = fileFolderRepository;
            _sendingFileRepository = sendingFileRepository;
            _workScheduleRepository = workScheduleRepository;
            _meetingContentRepository = meetingContentRepository;
            _documentFileRepository = documentFileRepository;
            _projectRepository = projectRepository;
            _signatureApprovalRepository = signatureApprovalRepository;
        }




        public async Task<DataStatistics> GetStatistics(StatisticFilter filter)
        {
            var dataStatistics = new DataStatistics();
            var userFiles = await _documentFileRepository.GetDocumentFileOfUser(filter);
            dataStatistics.UserFiles = userFiles != null && userFiles.Count > 0 ?
                ObjectMapper.Map<List<DocumentFileWithNavProperties>, List<DocumentFileWithNavPropertiesDto>>(userFiles) : null;

            dataStatistics.ReadingRate = await _sendingFileRepository.GetReadingRateOfUser(filter.UserId);

            dataStatistics.TotalFileNeedToSign = filter.UserId.HasValue ? await _documentFileRepository.GetTotalFileNeedToSignByUserId(filter.UserId.Value) : 0;

            dataStatistics.WorkStatistics = await _projectRepository.WorkStatistics(filter.UserId, filter.StartDay, filter.EndDay);

            var meetingContents = await _meetingContentRepository.GetListAsync(filter.StartDay,
                filter.EndDay, true);

            var workSchedules = await _workScheduleRepository.GetListAsync(filter.StartDay, filter.EndDay);

            var folders = await _fileFolderRepository.GetMostPopularFolder(filter.FolderTop);

            foreach (var item in folders)
            {
                dataStatistics.FolderItems.Add(new DataItem()
                {
                    Label = item.FileFolder.Name,
                    Value = item.FileCount,
                    LabelWithValue = $"{item.FileFolder.Name} :{item.FileCount}"
                });
            }

            if (filter.IsGetDownloadRate)
            {

                var fileCount = await _documentFileRepository.GetQueryable()
                    .CountAsync(x => !x.IsDeleted);
                var totalDownloads = _documentFileRepository.GetQueryable()
                    .Sum(x => x.DownloadCount);
                var totalPrints = _documentFileRepository.GetQueryable().Sum(x => x.PrintCount);

                var fileStat = new FileStatistics();
                fileStat.DownloadCount = totalDownloads;
                fileStat.PrintCount = totalPrints;
                fileStat.FileCount = fileCount;
                dataStatistics.FileStatistics = fileStat;
            }


            dataStatistics.MeetingContents = meetingContents != null && meetingContents.Count > 0 ? ObjectMapper.Map<List<MeetingContent>, List<MeetingContentDto>>(meetingContents) : null;
            dataStatistics.WorkSchedules = workSchedules != null && workSchedules.Count > 0 ? ObjectMapper.Map<List<WorkSchedule>, List<WorkScheduleDto>>(workSchedules) : null;

            if (filter.UserId.HasValue && filter.UserId.Value != Guid.Empty)
            {
                var approvalCount = await _signatureApprovalRepository
                    .GetQueryable()
                    .Where(c =>
                        !c.IsDelete
                        && c.Status == Core.Enum.ApprovalStatus.Pending
                        && c.Signers.Any(x => !x.IsDeleted && x.UserId == filter.UserId && x.Status == Core.Enum.ApproverAction.None)
                    )
                    .CountAsync();
                dataStatistics.ApprovalCount = approvalCount;
            }

            return dataStatistics;
        }

        public async Task<List<DepartmentTaskDto>> GetDepartmentTaskPerformance(DepartmentTaskFilter filter)
        {


            return await _projectRepository
                .GetTaskDepartmentStatistics(filter.DepartmentId, filter.StartDay, filter.EndDay); ;
        }
    }
}