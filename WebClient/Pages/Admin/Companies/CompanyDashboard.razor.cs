using BlazorDateRangePicker;
using Contract.Statistics;
using Contract.UnitStatistics;
using Radzen;

namespace WebClient.Pages.Admin.Companies
{
    public partial class CompanyDashboard
    {
        public string HeaderTitle = "Company Dashboard";
        public StatisticFilter StatisticFilter { get; set; } = new StatisticFilter();
        public Dictionary<string, DateRange> DateRanges { get; set; } = new Dictionary<string, DateRange>();
        public (DateTimeOffset? StartDay, DateTimeOffset? EndDay) Timeline = (null, null);
        DataItem[] icd10Chart, genderChart, typeHealthChart;
        public bool IsLoading { get; set; } = true;
        protected override async Task OnInitializedAsync()
        {
        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {

            if (firstRender)
            {
                HeaderTitle = L["MyDashboard"];
                IsLoading = false;
                (DateRanges, Timeline.StartDay, Timeline.EndDay) = await GetDateRangePickersWithDefault();
                (StatisticFilter.StartDay, StatisticFilter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);
                await GetDashboards();
                StateHasChanged();
            }
        }
        public async Task GetDashboards()
        {
            var result = await _xmlService.GetDashboardService(StatisticFilter);
            if (result.IsSuccess)
            {
                genderChart = result.Data.GenderChart;
                typeHealthChart = result.Data.TypeHealthChart;
                icd10Chart = result.Data.ICD10Chart;
            }
            else
            {
                NotifyMessage(NotificationSeverity.Error, result.Message, 4000);
            }
        }

        public async Task OnChangedDate()
        {
            (StatisticFilter.StartDay, StatisticFilter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);
            await GetDashboards();
        }
    }
}