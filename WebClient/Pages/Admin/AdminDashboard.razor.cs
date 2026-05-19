using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Contract.Departments;
using Contract.MeetingContents;
using Contract.SendingFiles;
using Contract.Statistics;
using Contract.UnitStatistics;
using Contract.WorkSchedules;
using Core.Enum;
using MudBlazor;
using Radzen;
using WebClient.Components;
using DateRange = BlazorDateRangePicker.DateRange;

namespace WebClient.Pages.Admin
{
    public partial class AdminDashboard
    {
         public string HeaderTitle = "Admin Dashboard";

        public DataStatistics DataStatistics { get; set; } = new DataStatistics();
        public StatisticFilter StatisticFilter { get; set; } = new StatisticFilter();
        public DepartmentTaskFilter DeptTaskFilter { get; set; } = new DepartmentTaskFilter();
        public List<DepartmentTaskDto> DepartmentTasks { get; set; }= new List<DepartmentTaskDto>();

        public List<DataItem>  DepartmentTaskCountChart  { get; set; } = new List<DataItem>();
        public ValueAxis DepartmentTaskAxis = new ValueAxis();
        public List<DataItem>  DepartmentTaskProgressCountChart  { get; set; } = new List<DataItem>();
        public ValueAxis TaskProgressAxis = new ValueAxis();

        public bool IsLoading { get; set; } = true;
        public bool IsLoadingChart { get; set; } = true;
        public Dictionary<string, DateRange> DateRanges { get; set; } = new Dictionary<string, DateRange>();
        public (DateTimeOffset? StartDay, DateTimeOffset? EndDay) Timeline = (null, null);
        
        public RZModel ScheduleFileView { get; set;}
        public RZModel ContentFileView { get; set;}
        
        public MeetingContentDto SelectedContent { get; set; }
        public WorkScheduleDto  SelectedSchedule { get; set; }
        
        public List<DepartmentDto> SelectionHierarchicalDepartments { get; set; } = new List<DepartmentDto>();
        public List<DepartmentDto> Departments { get; set; } = new List<DepartmentDto>();
        public TaskStatusType? DeptTaskStatus { get; set; } = TaskStatusType.Completed;
        
        public IEnumerable<string> ChartFills { get; set; }
        
        protected override async Task OnInitializedAsync()
        {
           
        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                HeaderTitle = L["MyDashboard"];
                await Init();
                await GetDepartments();
                await GetStatistics();
                await GetDepartmentTasks();
                IsLoading = false;
                StateHasChanged();
            }
        }

        public async Task GetStatistics()
        {
            IsLoadingChart = true;
            DataStatistics = await _statisticsService.GetStatistics(StatisticFilter);
            
            if (!DataStatistics.FolderItems.Any(x => x.Value > 0))
            {
                DataStatistics.FolderItems.Add(new DataItem(){Value = 0.00001,LabelWithValue = "Default"});
            }
            IsLoadingChart = false;
        }

        public async Task GetDepartmentTasks()
        {
            IsLoadingChart = true;
            DepartmentTasks = await _statisticsService.GetDepartmentTaskPerformance(DeptTaskFilter);

            DepartmentTaskCountChart = new List<DataItem>();
            DepartmentTaskProgressCountChart = new List<DataItem>();
          
            foreach (var item in DepartmentTasks)
            {
                DepartmentTaskCountChart.Add(new DataItem()
                {
                    Value = item.TaskInfos.Count,
                    Label = item.Department.Name
                });
                
                DepartmentTaskProgressCountChart.Add(new DataItem()
                {
                    Value = DeptTaskStatus != TaskStatusType.Overdue? item.TaskInfos.Count(x=>x.TaskStatusType == DeptTaskStatus) 
                        : item.TaskInfos.Count(x=>x.TaskStatusType != TaskStatusType.Completed  && x.TaskStatusType != TaskStatusType.Rejected && x.EndDate <= DeptTaskFilter.EndDay),
                    Label = item.Department.Name
                });
            }

            try
            {
                ConfigDepartmentTaskAxis();
                ConfigDepartmentTaskProgressAxis();
            }
            catch (Exception e)
            {
                
            }




            IsLoadingChart = false;
        }

        public void ConfigDepartmentTaskAxis()
        {
            DepartmentTaskAxis = new ValueAxis();

            var max =(int) DepartmentTaskCountChart.Max(x => x.Value);
            if (max == 0)  max = 1;
            var step = (int) max / 3;
            if (step > 10)
            {
                step =(step/10)*10 ;
            }
            if (step == 0) step = 1;
            // làm tròn số
            

            DepartmentTaskAxis.Max = max;
            DepartmentTaskAxis.Step = step;
            DepartmentTaskAxis.Min = 0;
            
        }
        
        public void ConfigDepartmentTaskProgressAxis()
        {
            TaskProgressAxis = new ValueAxis();

            var max =(int) DepartmentTaskProgressCountChart.Max(x => x.Value);
            if (max == 0)  max = 1;
            var step = (int) max / 3;
            if (step > 10)
            {
                step = (step/10)*10 ;
            }
            if (step == 0) step = 1;
           
            
            
            TaskProgressAxis.Max = max;
            TaskProgressAxis.Step = step;
            TaskProgressAxis.Min = 0;

            var itemCount = DepartmentTaskProgressCountChart.Count;
            if (itemCount > 20)
            {
                TaskProgressAxis.LabelAxisSize = itemCount * 25;

            }
          

        }
        
        
        
        
        
        public async Task Init()
        {
         
            (DateRanges,Timeline.StartDay,Timeline.EndDay) = await GetDateRangePickersWithDefault();
            StatisticFilter.FolderTop = 5;
            StatisticFilter.IsGetDownloadRate = true;
            (StatisticFilter.StartDay, StatisticFilter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);
            (DeptTaskFilter.StartDay, DeptTaskFilter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);
            StatisticFilter.UserId = null;
            ChartFills = new[] { "#19A9A8", "#FD97BF", "#C6D7A3", "#F89E9F", "#FDD78D", "#BAB1FF" };
        }
        
        
        
        public async Task GetDepartments()
        {
            Departments = await _departmentService.GetListAsync();
            var roots =
                Departments.Where(x => x.ParentCode == null);
            foreach (var item in roots)
            {
                TransformHierarchicalTreeOfDepartments(item, 0, SelectionHierarchicalDepartments);
            }
            
            

        }
        
        public void TransformHierarchicalTreeOfDepartments(DepartmentDto root, int level,
            List<DepartmentDto> hierarchicalIssuingAgencies)
        {

            var icon = SetSpaceByLevel(level);
            root.Name = icon + root.Name;
            hierarchicalIssuingAgencies.Add(root);
            var childNode = Departments.Where(x => x.ParentCode == root.Id);

            foreach (var item in childNode)
            {
               
                TransformHierarchicalTreeOfDepartments(item, level + 1, hierarchicalIssuingAgencies);
            }

        }
        
        public async Task OnChangeSelectedDepartments(object value)
        {
            await  GetDepartmentTasks();
        }
        
        
       
        private static string? SetSpaceByLevel(int level)
        {
            var space = "";
            for (int i = 0; i < level; i++)
            {
                space += "-";
            }

            return space;
        }
        
        void OnSeriesClick(SeriesClickEventArgs args)
        {
           
        }
        public async Task OnChangedDate()
        {
            (StatisticFilter.StartDay, StatisticFilter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);
            (DeptTaskFilter.StartDay,DeptTaskFilter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);
            await GetStatistics();
            await GetDepartmentTasks();
        }
        
        async Task GotoViewDocumentFile(SendingFileDto dto)
        {
            _navigationManager.NavigateTo($"view-document-file?fileId={dto.FileId}");
        }

        
        public Color SetColorByStatus(TaskStatusType taskStatus)
        {
            switch (taskStatus)
            {
                case TaskStatusType.Open:
                {
                    return Color.Tertiary;
                }
                case TaskStatusType.NeedReview:
                {
                    return Color.Secondary;
                }
                case TaskStatusType.Pending:
                {
                    return Color.Warning;
                }
                case TaskStatusType.InProcess:
                {
                    return Color.Primary;
                }

                case TaskStatusType.Rejected:
                {
                    return Color.Error;
                }

                case TaskStatusType.Completed:
                {
                    return Color.Success;
                }
                case TaskStatusType.Overdue:
                {
                    return Color.Dark;
                }
                
            }

            return Color.Warning;
        }
        
        
 
        
        public async Task OnChangeSelectedStatus(object value)
        {
            DepartmentTaskProgressCountChart = new List<DataItem>();
            
            
            foreach (var item in DepartmentTasks)
            {
                DepartmentTaskProgressCountChart.Add(new DataItem()
                {
                    Value =DeptTaskStatus != TaskStatusType.Overdue? item.TaskInfos.Count(x=>x.TaskStatusType == DeptTaskStatus) 
                        : item.TaskInfos.Count(x=>x.TaskStatusType != TaskStatusType.Completed && x.TaskStatusType != TaskStatusType.Rejected && x.EndDate <= DeptTaskFilter.EndDay),
                    Label = item.Department.Name
                });
            }

            try
            {
                ConfigDepartmentTaskProgressAxis();
            }
            catch (Exception e)
            {
                
            }
        }
        public void GoToMyProject(ProjectStatusType statusType)
        {
            _navigationManager.NavigateTo($"project?status={statusType}&&startDay={StatisticFilter.StartDay.Value.ToString("MM/dd/yyyy h:mm:ss tt")}&&endDay={StatisticFilter.EndDay.Value.ToString("MM/dd/yyyy h:mm:ss tt")}");
        }
        public void GoToMyTask(TaskStatusType statusType)
        {
            _navigationManager.NavigateTo($"tasks?status={statusType}&&startDay={StatisticFilter.StartDay.Value.ToString("MM/dd/yyyy h:mm:ss tt")}&&endDay={StatisticFilter.EndDay.Value.ToString("MM/dd/yyyy h:mm:ss tt")}");
        }

    }
    public class ValueAxis
    {
        public int Min = 1;
        public int Max = 1;
        public int Step = 1;


        public int LabelAxisSize = 450;
    }
}