using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using BlazorDateRangePicker;
using Contract.Comments;
using Contract.DoctorInfos;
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
    public partial class DashboardWeb
    {
        public string HeaderTitle = "Overview";

        public DataStatistics DataStatistics { get; set; } = new DataStatistics();
        public StatisticFilter StatisticFilter { get; set; } = new StatisticFilter();
        public List<DataItem> DataChart { get; set; } = new List<DataItem>();
        public ReportDashBoardDto Report { get; set; } = new ReportDashBoardDto();
        public List<DoctorInfoWithNavigationDto> TopRateDoctors { get; set; } = new List<DoctorInfoWithNavigationDto>();

        public bool IsLoading { get; set; } = true;
        public bool IsLoadingChart { get; set; } = true;
        public Dictionary<string, DateRange> DateRanges { get; set; } = new Dictionary<string, DateRange>();
        public (DateTimeOffset? StartDay, DateTimeOffset? EndDay) Timeline = (null, null);





        protected override async Task OnInitializedAsync()
        {
         
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                    {
                        HeaderTitle = L["Overview"];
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
            try
            {
                Report = await _dashboardService.GetDataDashBoard(new Contract.BaseFilterByDateTimeDto()
                {
                    FromDate = StatisticFilter.StartDay.Value,
                    ToDate = StatisticFilter.EndDay.Value
                });
                if (Report != null)
                {
                    DataChart = Report.Data;
                    TopRateDoctors = Report.Top10Doctor;
                }
            }
            catch (Exception ex)
            {

            }
          
            IsLoadingChart = false;
        }

        public async Task Init()
        {
            (DateRanges, Timeline.StartDay, Timeline.EndDay) = await GetDateRangePickersWithDefault();
            StatisticFilter.FolderTop = 5;
            (StatisticFilter.StartDay, StatisticFilter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);
            (StatisticFilter.StartDay, StatisticFilter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);
        }

        public async Task OnChangedDate()
        {
            (StatisticFilter.StartDay, StatisticFilter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);
            await GetMyStatistics();
        }
    }
}