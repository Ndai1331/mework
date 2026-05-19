using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlazorDateRangePicker;
using Contract.Comments;
using Contract.DocumentFiles;
using Contract.Files;
using Contract.Identity.UserManager;
using Contract.MeetingContents;
using Contract.SendingFiles;
using Contract.Statistics;
using Contract.UnitStatistics;
using Contract.WorkSchedules;
using Core.Enum;
using Core.Extension;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Radzen;
using WebClient.Components;
using WebClient.LanguageResources;

namespace WebClient.Pages.Admin
{
    public partial class MyDashboard
    {
        public string HeaderTitle = "My Dashboard";

        public DataStatistics DataStatistics { get; set; } = new DataStatistics();
        public StatisticFilter StatisticFilter { get; set; } = new StatisticFilter();

        public bool IsLoading { get; set; } = true;
        public bool IsLoadingChart { get; set; } = true;
        public Dictionary<string, DateRange> DateRanges { get; set; } = new Dictionary<string, DateRange>();
        public (DateTimeOffset? StartDay, DateTimeOffset? EndDay) Timeline = (null, null);
        
        public RZModel ScheduleFileView { get; set; }
        public RZModel ContentFileView { get; set; }

        public MeetingContentDto SelectedContent { get; set; }
        public WorkScheduleDto SelectedSchedule { get; set; }
        public DocumentFileDto ViewDocumentFile { get; set; } = new DocumentFileDto();
        public CreateUpdateCommentDto NewComment = new CreateUpdateCommentDto();
        public List<CommentWithNavPropertiesDto> CommentsDto = new List<CommentWithNavPropertiesDto>();
        public RZModel ViewModal;
        public string UserName { set; get; }

        #region Chart
        public class DataItemChart
        {
            public string Time { get; set; }
            public string Title { get; set; }
            public double Value { get; set; }
        }
        public DataItemChart[] ChartsCompletedTask { get; set; }
        public DataItemChart[] ChartsWorkingTask { get; set; }
        public DataItemChart[] ChartsOverdueTask { get; set; }
        public DataItemChart[] ChartsUrgentPriorityTask { get; set; }
        public DataItemChart[] ChartsNormalPriorityTask { get; set; }
        public DataItemChart[] ChartsHighPriorityTask { get; set; }
        public DataItemChart[] ChartsLowPriorityTask { get; set; }

        #endregion
        protected override async Task OnInitializedAsync()
        {

        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["MyDashboard"];
                    await Init();
                    await GetMyStatistics();
                    IsLoading = false;
                    StateHasChanged();
                }
                    , ActionType.LoadData);

            }
        }



        public async Task GetMyStatistics()
        {
            IsLoadingChart = true;
            DataStatistics = await _statisticsService.GetStatistics(StatisticFilter);
            if (!DataStatistics.FolderItems.Any(x => x.Value > 0))
            {
                DataStatistics.FolderItems.Add(new DataItem() { Value = 0.00001, LabelWithValue = "Default" });
            }


            if (DataStatistics.WorkStatistics != null && DataStatistics.WorkStatistics.DetailTaskStatistics != null)
            {
                // nếu nhiều hơn 1 tháng thì count theo tháng
                var listMonthYear = DataStatistics.WorkStatistics.DetailTaskStatistics.Select(x => new { x.Date.Month, x.Date.Year }).Distinct().ToList();
                if (listMonthYear.Count > 3)
                {
                    ChartsCompletedTask = new DataItemChart[listMonthYear.Count];
                    ChartsOverdueTask = new DataItemChart[listMonthYear.Count];
                    ChartsUrgentPriorityTask = new DataItemChart[listMonthYear.Count];
                    ChartsNormalPriorityTask = new DataItemChart[listMonthYear.Count];
                    ChartsLowPriorityTask = new DataItemChart[listMonthYear.Count];
                    ChartsHighPriorityTask = new DataItemChart[listMonthYear.Count];
                    for (int index = 0; index < listMonthYear.Count; index++)
                    {
                        var monthYear = listMonthYear[index];
                        var data = DataStatistics.WorkStatistics.DetailTaskStatistics.Where(x => x.Date.Month == monthYear.Month && x.Date.Year == monthYear.Year).ToList();
                        ChartsCompletedTask[index] = new DataItemChart() { Time = monthYear.Month + "/" + monthYear.Year, Value = data.Sum(x => x.CompletedTaskCount) };
                        ChartsOverdueTask[index] = new DataItemChart() { Time = monthYear.Month + "/" + monthYear.Year, Value = data.Sum(x => x.OverDueTaskCount) };
                        ChartsUrgentPriorityTask[index] = new DataItemChart() { Time = monthYear.Month + "/" + monthYear.Year, Value = data.Sum(x => x.UrgentPriorityTaskCount) };
                        ChartsNormalPriorityTask[index] = new DataItemChart() { Time = monthYear.Month + "/" + monthYear.Year, Value = data.Sum(x => x.NormalPriorityTaskCount) };
                        ChartsLowPriorityTask[index] = new DataItemChart() { Time = monthYear.Month + "/" + monthYear.Year, Value = data.Sum(x => x.LowPriorityTaskCount) };
                        ChartsHighPriorityTask[index] = new DataItemChart() { Time = monthYear.Month + "/" + monthYear.Year, Value = data.Sum(x => x.HighPriorityTaskCount) };
                    }
                }
                else
                {
                    ChartsCompletedTask = DataStatistics.WorkStatistics.DetailTaskStatistics.Select(x => new DataItemChart() { Time = x.Date.ToString("dd/MM/yyyy"), Value = x.CompletedTaskCount }).ToArray();
                    ChartsOverdueTask = DataStatistics.WorkStatistics.DetailTaskStatistics.Select(x => new DataItemChart() { Time = x.Date.ToString("dd/MM/yyyy"), Value = x.OverDueTaskCount }).ToArray();
                    ChartsUrgentPriorityTask = DataStatistics.WorkStatistics.DetailTaskStatistics.Select(x => new DataItemChart() { Time = x.Date.ToString("dd/MM/yyyy"), Value = x.UrgentPriorityTaskCount }).ToArray();
                    ChartsNormalPriorityTask = DataStatistics.WorkStatistics.DetailTaskStatistics.Select(x => new DataItemChart() { Time = x.Date.ToString("dd/MM/yyyy"), Value = x.NormalPriorityTaskCount }).ToArray();
                    ChartsLowPriorityTask = DataStatistics.WorkStatistics.DetailTaskStatistics.Select(x => new DataItemChart() { Time = x.Date.ToString("dd/MM/yyyy"), Value = x.LowPriorityTaskCount }).ToArray();
                    ChartsHighPriorityTask = DataStatistics.WorkStatistics.DetailTaskStatistics.Select(x => new DataItemChart() { Time = x.Date.ToString("dd/MM/yyyy"), Value = x.HighPriorityTaskCount }).ToArray();
                }

            }
            IsLoadingChart = false;

        }

        public async Task Init()
        {
            (DateRanges, Timeline.StartDay, Timeline.EndDay) = await GetDateRangePickersWithDefault();

            UserName = await GetUserName_Times_viewfile();
            var userId = await GetUserIdAsync();
            StatisticFilter.FolderTop = 5;
            (StatisticFilter.StartDay, StatisticFilter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);
            (StatisticFilter.StartDay, StatisticFilter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);
            StatisticFilter.UserId = userId;
        }


        void OnSeriesClick(SeriesClickEventArgs args)
        {
        }

        public async Task OnChangedDate()
        {
            (StatisticFilter.StartDay, StatisticFilter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);
            await GetMyStatistics();
        }

        public async void NavigateToTask(DocumentFileDto file)
        {
            var fileId = await _uploadService.CreateStaticFile(new CreateUpdateStaticFileDto()
            {
                URL = file.URL,
                Name = file.Name,
                Path = file.AbsolutePath,
                Extension = file.Extentions,
                FileType = Core.Enum.FileTypes.Document
            });
            _navigationManager.NavigateTo($@"my-task?attachedFileId={fileId}");
        }

        public async Task UpdateRead(SendingFileDto dto)
        {
            if (!dto.Status)
            {
                var item = ObjectMapper.Map<SendingFileDto, CreateUpdateSendingFileDto>(dto);
                item.Status = true;
                await _sendingFileService.UpdateAsync(item, dto.Id);
            }
        }

        public MudBlazor.Color SetColorByStatus(ScheduleStatus status)
        {
            switch (status)
            {
                case ScheduleStatus.Anticipation:
                    {
                        return MudBlazor.Color.Primary;
                    }

                case ScheduleStatus.Cancel:
                    {
                        return MudBlazor.Color.Error;
                    }

                case ScheduleStatus.Finish:
                    {
                        return MudBlazor.Color.Success;
                    }

                case ScheduleStatus.Issuing:
                    {
                        return MudBlazor.Color.Info;
                    }
            }

            return MudBlazor.Color.Tertiary;
        }


        public async Task ShowScheduleFileView(WorkScheduleDto item)
        {
            SelectedSchedule = item;
            await ScheduleFileView.ShowModel();
        }

        public void HideScheduleFileView()
        {
            ScheduleFileView.HideModel();
        }

        public async Task ShowMeetingContentFileView(MeetingContentDto item)
        {
            SelectedContent = item;
            await ContentFileView.ShowModel();
        }

        public void HideMeetingContentFileView()
        {
            ContentFileView.HideModel();
        }


        public void GoToMyProject(ProjectStatusType statusType)
        {
            _navigationManager.NavigateTo($"my-project?status={statusType}&&startDay={StatisticFilter.StartDay.Value.ToString("MM/dd/yyyy h:mm:ss tt")}&&endDay={StatisticFilter.EndDay.Value.ToString("MM/dd/yyyy h:mm:ss tt")}");
        }
        public void GoToMyTask(TaskStatusType statusType)
        {
            _navigationManager.NavigateTo($"my-task?status={statusType}&&startDay={StatisticFilter.StartDay.Value.ToString("MM/dd/yyyy h:mm:ss tt")}&&endDay={StatisticFilter.EndDay.Value.ToString("MM/dd/yyyy h:mm:ss tt")}");
        }

        async Task ViewDownloadFile(string url, Guid documentFileId)
        {
            ViewDocumentFile.DownloadCount += 1;
            await JS.InvokeVoidAsync("downloadURI", url, DateTime.Now.Date.ToString());
            await _documentFileService.UpdateDownloadCountAsync(documentFileId);
            StateHasChanged();
        }

        async Task PrintFile(Guid documentFileId)
        {
            ViewDocumentFile.PrintCount += 1;
            await _documentFileService.UpdatePrintCountAsync(documentFileId);
            await JS.InvokeVoidAsync("printAsFile", "bv-199");
        }

        async Task GotoViewDocumentFile(DocumentFileWithNavPropertiesDto dto)
        {
            if (!dto.SendingFile.Status)
            {
                dto.SendingFile.Status = true;
                var sendingFile = ObjectMapper.Map<SendingFileDto, CreateUpdateSendingFileDto>(dto.SendingFile);
                await _sendingFileService.UpdateAsync(sendingFile, dto.SendingFile.Id);
            }

            NewComment = new CreateUpdateCommentDto()
            {
                ContentType = CommentContentType.Note,
                CreatedBy = await GetUserIdAsync(),
                DestinationId = dto.File.Id,
                CreationDate = DateTime.Now,
                CommentType = CommentType.File
            };
            ViewDocumentFile = dto.File;
            await InvokeAsync(async () =>
            {
                CommentsDto = await _commentService
                    .GetListWithNavProperties(new CommentFilter() { DestinationId = dto.File.Id });
            }, ActionType.GetList);

            await ViewModal.ShowModel();
        }


        async Task SendComment()
        {
            if (!NewComment.Content.IsNullOrWhiteSpace())
            {
                await InvokeAsync(async () =>
                {
                    var comment = await _commentService.CreateAsync(NewComment);
                    NewComment.Content = "";
                    CommentsDto.AddFirst(new CommentWithNavPropertiesDto()
                    {
                        User = new UserIdentityDto() { FullName = "You commented", Id = await GetUserIdAsync() },
                        Comment = comment
                    });
                }, ActionType.Create);
            }
        }

    }
}