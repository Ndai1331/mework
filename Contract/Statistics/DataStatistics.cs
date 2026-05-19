using Contract.DocumentFiles;
using Contract.MeetingContents;
using Contract.UnitStatistics;
using Contract.WorkSchedules;

namespace Contract.Statistics
{
    public class DataStatistics
    {
        public List<DocumentFileWithNavPropertiesDto> UserFiles { get; set; } = new List<DocumentFileWithNavPropertiesDto>();
        public double ReadingRate { get; set; } = default;
        public WorkStatistics WorkStatistics { get; set; } = new WorkStatistics();
        public int TotalFileNeedToSign { get; set; } = 0;
        public List<DataItem> FolderItems { get; set; } = new List<DataItem>();
        public List<WorkScheduleDto> WorkSchedules { get; set; } = new List<WorkScheduleDto>();
        public List<MeetingContentDto> MeetingContents { get; set; } = new List<MeetingContentDto>();

        public FileStatistics FileStatistics { get; set; } = new FileStatistics();

        public int ApprovalCount { get; set; } = 0;
    }

    public class WorkStatistics
    {
        public int InProcessTaskCount { get; set; }
        public int CompletedTaskCount { get; set; }
        public int CompletedProjectCount { get; set; }
        public int InProcessProjectCount { get; set; }
        public int OverDueTaskCount { get; set; }
        public int OverDueProjectCount { get; set; }

        public List<DetailTaskStatistics> DetailTaskStatistics { get; set; } = new List<DetailTaskStatistics>();
    }
    public class DetailTaskStatistics
    {
        public DateTime Date { get; set; }
        public int InProcessTaskCount { get; set; } = 0;
        public int CompletedTaskCount { get; set; } = 0;
        public int OverDueTaskCount { get; set; } = 0;
        public int HighPriorityTaskCount { get; set; } = 0;
        public int NormalPriorityTaskCount { get; set; } = 0;
        public int UrgentPriorityTaskCount { get; set; } = 0;
        public int LowPriorityTaskCount { get; set; } = 0;
    }


    public class FileStatistics
    {
        public int DownloadCount { get; set; }
        public int PrintCount { get; set; }
        public int FileCount { get; set; }

    }

    // public class DepartmentTaskDto
    // {
    //     public BasicDepartmentInfoDto Department = new BasicDepartmentInfoDto();
    //     public List<BasicTaskInfoDto> TaskInfos = new List<BasicTaskInfoDto>();
    //
    // }
}