using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BlazorDateRangePicker;
using Blazorise;
using Contract.UserReviews;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using WebClient.Shared;

namespace WebClient.Pages.Admin
{
    public partial class FeedbackAboutMe
    {
        [Inject] IMessageService _messageService { get; set; }
        public List<UserReviewWithNavigationPropertiesDto> Reviews { get; set; } =  new List<UserReviewWithNavigationPropertiesDto>();
        
        public Modal ViewDetailModal = new Modal();

        public DefaultModal DefaultModal = new DefaultModal();

        public string HeaderTitle { get; set; } = "Nhận xét về tôi";
        public Dictionary<string, DateRange> DateRanges { get; set; } = new Dictionary<string, DateRange>();
        public (DateTimeOffset? StartDay, DateTimeOffset? EndDay) Timeline = (null, null);

        public UserReviewFilter Filter { get; set; } = new UserReviewFilter();


        public FeedbackAboutMe()
        {
            
        }


        protected override async Task OnInitializedAsync()
        {
        }

        protected override async void OnAfterRender(bool firstRender)
        {
            HeaderTitle = L["FeedbackAboutMe"];

            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    DateRanges = await GetDateRangePickers();
                    Filter.UserId = await GetUserIdAsync();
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
    }
}