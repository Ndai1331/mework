using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using BlazorDateRangePicker;
using Contract.UnitStatistics;
using Contract.UnitTypes;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using Radzen;
using WebClient.LanguageResources;

namespace WebClient.Pages.Admin
{
    public partial class UnitStatistics
    {
        public List<DataItem> UnitReviewDataItems = new List<DataItem>();
        public List<DataItem> DetailUnitReviewDataItems = new List<DataItem>();

        public bool IsLoading { get; set; } = true;
        
        public Dictionary<string, DateRange> DateRanges { get; set; } = new Dictionary<string, DateRange>();
        public (DateTimeOffset? StartDay, DateTimeOffset? EndDay) Timeline = (null, null);
        public UnitReviewStatisticsDto Stat = new UnitReviewStatisticsDto();

        public string HeaderTitle { get; set; } = "Dashboard";

        public UnitStatisticsFilter Filter { get; set; }
        public List<UnitTypeDto> Types { get; set; }

       
        public UnitStatistics()
        {
            Filter = new UnitStatisticsFilter();
        }

        protected override async Task OnInitializedAsync()
        {
           
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["SurveyDashboard"];
                    DateRanges = await GetDateRangePickers();
                    await GetUnitStatisticsByReviewDateRange();
                    await GetUnitTypes();
                    StateHasChanged();
                }, ActionType.LoadData, false);
            }
        }

        public async Task GetUnitStatisticsByReviewDateRange()
        {
                Stat = await _unitStatisticsService.GetUnitReviewStatistics(Filter);
                UnitReviewDataItems = Stat.UnitReviewItems;
                UnitReviewDataItems.Add(new DataItem(){Label = "",Value = 0});
                DetailUnitReviewDataItems = Stat.DetailUnitReviewItems;

                foreach (var item in DetailUnitReviewDataItems)
                {
                    item.LabelWithValue = $"{item.Label}: {item.Value}";
                }
                
                IsLoading = false;
        }
        
        

        public async Task OnChangedDate()
        {
            (Filter.StartDay, Filter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay,Timeline.EndDay);
;            await GetUnitStatisticsByReviewDateRange();
        }


        void OnSeriesClick(SeriesClickEventArgs args)
        {
           
        }

        public async Task GetUnitTypes()
        {
            Types =  await _unitStatisticsService.LookUpUnitTypes();
        }
        
        public async Task OnChangeSelectedTypes(object value)
        {
            Filter.UnitTypeId = (Guid?)value;
            await GetUnitStatisticsByReviewDateRange();
        }
        
        string FormatAsNumber(object value)
        {
            return ((double)value).ToString("0.0");
        }
    }
   
}