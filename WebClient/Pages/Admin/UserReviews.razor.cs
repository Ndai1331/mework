using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using Blazorise;
using Contract.UserReviews;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using WebClient.Helper;
using WebClient.Shared;
using DateRange = BlazorDateRangePicker.DateRange;

namespace WebClient.Pages.Admin
{
    public partial class UserReviews
    {
        [Inject] IMessageService _messageService { get; set; }
        public List<UserReviewWithNavigationPropertiesDto> Reviews { get; set; } =  new List<UserReviewWithNavigationPropertiesDto>();
        
        public Modal ViewDetailModal = new Modal();

        public DefaultModal DefaultModal = new DefaultModal();

        public string HeaderTitle { get; set; } = "Nhận xét nhân viên";
        public Dictionary<string, DateRange> DateRanges { get; set; } = new Dictionary<string, DateRange>();
        public (DateTimeOffset? StartDay, DateTimeOffset? EndDay) Timeline = (null, null);

        public UserReviewFilter Filter { get; set; } = new UserReviewFilter();


        public UserReviews()
        {
            
        }


        protected override async Task OnInitializedAsync()
        {
        }

        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                HeaderTitle = L["UserReview"];

                await InvokeAsync(async () =>
                {
                    DateRanges = await GetDateRangePickers();
                    await GetUserReviews();
                    StateHasChanged();
                }, ActionType.LoadData, false);
         
            }
        }

        public async Task GetUserReviews()
        {
            Reviews = await _userReviewService.GetListWithNavigationPropertiesAsync(Filter);
        }
        
        public async Task ShowConfirmMessage(Guid reviewId)
        {
            if ( await _messageService.Confirm( "Are you sure you want to confirm?", "Confirmation" ) )
            {
                await InvokeAsync(async () =>
                {
                    await DeleteUserReview(reviewId);
                }, ActionType.Delete, true);
            }
            
        }
        public async Task DeleteUserReview(Guid reviewId)
        {
            await _userReviewService.DeleteAsync(reviewId);
            await GetUserReviews();
        }
        

        public async Task ShowViewDetailModal(Guid reviewId)
        {
            await ViewDetailModal.Show();
        }
        public void HideViewDetailModal()
        {
            ViewDetailModal.Hide();
        }
        
        public async Task OnChangedDate()
        {
            (Filter.StartDay, Filter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay,Timeline.EndDay);
            await GetUserReviews();
        }
        public string SetIconByEnum(LevelSatisfactionType type)
        {
            switch (type)
            {
                case LevelSatisfactionType.VeryGood:
                {
                    return Icons.Material.Filled.Favorite;
                }
                case LevelSatisfactionType.Good:
                {
                    return Icons.Material.Filled.Mood;

                }
                case LevelSatisfactionType.Fair:
                {
                    return Icons.Material.Filled.ThumbUp;

                }
                case LevelSatisfactionType.Poor:
                {
                    return Icons.Material.Filled.SentimentDissatisfied;

                }
                case LevelSatisfactionType.VeryPoor:
                {
                    return Icons.Material.Filled.SentimentVeryDissatisfied;
                }
                default:
                {
                    return Icons.Material.Filled.Mood;
                }
            }
            
        }
        public async void GotoGreetingCard()
        {
            _navigationManager.NavigateTo("greeting-cards");
        }
        public async Task DownloadExcelReport()
        {
            var rowsReviews = new List<UserReviewRow>();

            foreach (var item in Reviews)
            {

                if (item.UserReview.Note != null)
                {
                    rowsReviews.Add(new UserReviewRow()
                    {

                        CreationTime = item.UserReview.CreationTime.ToString(),
                        ReviewerName = item.Reviewer.FullName.ToString(),
                        ReviewedPersonName = item.ReviewedPerson.FullName.ToString(),
                        Note = "Lời nhắn: " + item.UserReview.Note.ToString(),
                        LevelSatisfaction = item.UserReview.LevelSatisfaction.ToString(),

                    });

                }
                else
                {
                    rowsReviews.Add(new UserReviewRow()
                    {

                        CreationTime = item.UserReview.CreationTime.ToString(),
                        ReviewerName = item.Reviewer.FullName.ToString(),
                        ReviewedPersonName = item.ReviewedPerson.FullName.ToString(),
                        Note = "Lời nhắn: không",
                        LevelSatisfaction = item.UserReview.LevelSatisfaction.ToString(),

                    });
                }

            }
            var bytes = ExportHelper.GenerateUnitReviewExcelBytes(rowsReviews, L, typeof(UserReviewRow));
            await _downloadFile.DownloadFileAsync(bytes, "xlsx", "UserReviews");
        }
        public class UserReviewRow
        {
            public string CreationTime { get; set; }
            public string ReviewerName { get; set; }
            public string? ReviewedPersonName { get; set; }
            public string Note { get; set; }
            public string LevelSatisfaction { get; set; }
        }
    }
}