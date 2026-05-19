using Contract.Identity.UserManager;
using Contract.UserReviews;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using Radzen;
using WebClient.Exceptions;
using WebClient.Models;
using WebClient.Service.Upload;
using WebClient.Service.UserReviews;
using WebClient.Service.Users;
using WebClient.Setting;
using WebClient.Shared;

namespace WebClient.Pages.Admin.Reviews
{
    public partial class ReviewList 
    {
        [Inject]
        private UserReviewService UserReviewService { get; set; }
        [Inject]
        private IJSRuntime JS { get; set; }
        public Guid UserLoginId { get; set; }  = Guid.Empty;
        public int TotalItem { set; get; } = 0;
        public List<UserReviewDto> Reviews { get; set; } = new();
        public UserReviewReportDto Report { get; set; } = new();
        public UserReviewFilter Filter { get; set; } = new();
        public bool IsLoading { get; set; } = true;
        public int Max { get; set; } = 10;
        public int Step { get; set; } = 1;
        
        public (DateTimeOffset? StartDay, DateTimeOffset? EndDay) Timeline = (null, null);
        public Dictionary<string, BlazorDateRangePicker.DateRange> DateRanges { get; set; } = new Dictionary<string, BlazorDateRangePicker.DateRange>();

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
        }
        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                try
                {
                    await InitTime();
                    UserLoginId = await GetUserIdAsync();
                    await GetReviews(null);
                    await GetReport();
                }
                catch(Exception ex)
                {
                    NotifyMessage(NotificationSeverity.Error,ex.Message, 4000);
                }
                finally
                {
                    StateHasChanged();
                }
            }
        }
        private async Task NavigateBack()
        {
            await JS.InvokeVoidAsync("history.back"); // Điều hướng quay lại trang trước
        }
        public async Task InitTime()
        {
            (DateRanges, Timeline.StartDay, Timeline.EndDay) = await GetDateRangePickersWithDefault();
            (Filter.StartDay, Filter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);
        }
        public async Task OnChangedDate()
        {
            (Filter.StartDay, Filter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);
            await GetReviews();
            await GetReport();
        }

        public async Task GetReport()
        {
            var result = await UserReviewService.GetReportAsync(Filter);
            if (result.IsSuccess == true)
            {
                Report = result.Data;
                Max = Report.EmployeeReviews.Max(x => x.TotalReviews) % 10 == 0 ? Report.EmployeeReviews.Max(x => x.TotalReviews) : Report.EmployeeReviews.Max(x => x.TotalReviews) + 10 - (Report.EmployeeReviews.Max(x => x.TotalReviews) % 10);
                Step = (int)(Max / 10) <= 0 ? 1 :  (int)(Max / 10) ;
            }
        }
        public async Task GetReviews(LoadDataArgs? args = null)
        {
            IsLoading = true;

            if (args != null)
            {
                Filter.Skip = args.Skip ?? 0;
                Filter.Take = args.Top ?? 20;

                if (args.Filters != null)
                {
                    Filter.ReviewerFullName = null;
                    Filter.ReviewerPhone = null;
                    Filter.UserFullName = null;
                    Filter.AttachedImageURL = null;
                    Filter.Note = null;
                    Filter.LevelSatisfactionType = null;

                    foreach (var filter in args.Filters)
                    {
                        if (nameof(Filter.ReviewerFullName) == filter.Property)
                            Filter.ReviewerFullName = (string)filter.FilterValue;

                        if (nameof(Filter.ReviewerPhone) == filter.Property)
                            Filter.ReviewerPhone = (string)filter.FilterValue;

                        if (nameof(Filter.UserFullName) == filter.Property) 
                            Filter.UserFullName = (string)filter.FilterValue;

                        if (nameof(Filter.AttachedImageURL) == filter.Property)
                            Filter.AttachedImageURL = (string)filter.FilterValue;

                        if (nameof(Filter.Note) == filter.Property) 
                            Filter.Note = (string)filter.FilterValue;   

                        if (nameof(Filter.LevelSatisfactionType) == filter.Property) 
                            Filter.LevelSatisfactionType = (LevelSatisfactionType)filter.FilterValue;
                    }
                }
            }

            var result = await UserReviewService.GetListAsync(Filter);

            await Task.Yield();

            if (result.IsSuccess == true)
            {
                Reviews = result.Data;
                TotalItem = result.Data.Count;
            }
            else
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);

            IsLoading = false;
        }


        public async Task DeleteReview(Guid id)
        {
            await UserReviewService.DeleteAsync(id);
            NotifyMessage(NotificationSeverity.Success, "Xoá đánh giá thành công", 2000);
        }
    }
}