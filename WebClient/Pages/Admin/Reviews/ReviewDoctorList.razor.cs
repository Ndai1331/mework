using Blazorise;
using Contract.Identity.UserManager;
using Contract.UserReviews;
using Core.Enum;
using Domain.GreetingCards;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Radzen;
using WebClient.Exceptions;
using WebClient.Setting;
using WebClient.Helper;
using WebClient.Models;

namespace WebClient.Pages.Admin.Reviews
{
    public partial class ReviewDoctorList 
    {
        [Inject] IConfiguration _configuration { get; set; }
        [Inject] IJSRuntime JS { get; set; }
        [Inject] NavigationManager NavigationManager { get; set; }
        public bool IsLoading { get; set; } = true;
        public List<UserBasicInfoDto> Users { get; set; } = new List<UserBasicInfoDto>();
        public CreateUpdateUserReviewDto NewReview { get; set; } = new CreateUpdateUserReviewDto();
        public Modal CreateModal = new Modal();
        private IBrowserFile AttachedImgFile { get; set; }
        public List<bool> IsSelected { get; set; } = new List<bool>() {false, false, false,};
        public List<MoodType> Types = new List<MoodType>();
        private PhoneBookFilter Filter = new PhoneBookFilter()
        {
            Role  = RoleClaimEnum.DOCTOR
        };
        public (DateTimeOffset? StartDay, DateTimeOffset? EndDay) Timeline = (null, null);
        public List<GreetingCard> Cards = new List<GreetingCard>();
        public Dictionary<string, BlazorDateRangePicker.DateRange> DateRanges { get; set; } = new Dictionary<string, BlazorDateRangePicker.DateRange>();
        public string QRCodeImage { get; set; }
        public Modal ReviewListModal = new Modal();
        public List<UserReviewDto> Reviews { get; set; } = new List<UserReviewDto>();


        protected override async Task OnInitializedAsync()
        {

        }

        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    await InitTime();
                    await GetUsers();
                    await GetCards();
                    IsLoading = false;
                    StateHasChanged();
                }, ActionType.LoadData, false);
            }
        }

        public async Task InitTime()
        {
            (DateRanges, Timeline.StartDay, Timeline.EndDay) = await GetDateRangePickersWithDefault();
            (Filter.StartDay, Filter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);
        }



        public async Task GetCards()
        {
           Cards =  await _greetingCardService.GetListAsync();
        }
        public async Task GetUsers()
        {
            Users = await _userManagerService.GetBasicInfoUsersWithNavigationAsync(Filter);
        }


        public void ConfigButtonGroup()
        {
            Types = new List<MoodType>();
            foreach (var item in Enum.GetValues(typeof(LevelSatisfactionType)))
            {
                Types.Add(new MoodType()
                {
                    Type = (LevelSatisfactionType)item,
                    IsSelected = false,
                    Icon = MoodType.SetIconByEnum((LevelSatisfactionType)item)
                });
            }

          Types = Types
               .OrderByDescending(x => x.Type).ToList();
          Types
              .FirstOrDefault().IsSelected = true;
        }

        public void OnChangeSelectedButton(bool value,MoodType item)
        {
            item.IsSelected = value;
            
           var types = Types.Where(x => x.Type != item.Type);
           
           foreach (var type in types)
           {
               type.IsSelected = false;
           }
           StateHasChanged();
        }

        public async Task ShowNewModal(Guid reviewedPersonId)
        {
            NewReview = new CreateUpdateUserReviewDto();
            AttachedImgFile = null;
            NewReview.ReviewedPersonId = reviewedPersonId;
            NewReview.ReviewerId = await GetUserIdAsync();
            NewReview.ReviewerFullName = Users.FirstOrDefault(x => x.Id == NewReview.ReviewerId)?.FullName;
            NewReview.ReviewerPhone = Users.FirstOrDefault(x => x.Id == NewReview.ReviewerId)?.PhoneNumber;
            if (NewReview.ReviewedPersonId == NewReview.ReviewerId)
            {
                NotifyMessage(NotificationSeverity.Warning,"Bạn không thể tự đánh giá chính mình", 4000);
                return;
            }
            
            ConfigButtonGroup();
            CreateModal.Show();
        }

        public async Task DownloadQRCode()
        {
            QRCodeImage = FileHelper.GenerateQRCode($"{_configuration["WebClient:BaseUrl"]}phone-book");
            await JS.InvokeVoidAsync("downloadQRCode", QRCodeImage, "PhoneBook");
        }

        public void HideNewModal()
        {
            NewReview = new CreateUpdateUserReviewDto();
            CreateModal.Hide();
        }


        public async Task CreateReview()
        {
            await InvokeAsync(async () =>
            {
                if (AttachedImgFile != null)
                {
                    var uploadedFile = await _uploadService.UploadUserAvatar(AttachedImgFile);
                    NewReview.AttachedImageURL = uploadedFile.URL;
                }

                NewReview.LevelSatisfaction = GetSelectedMood();

                await _userReviewService.CreateAsync(NewReview);
                HideNewModal();
            }, ActionType.Create, true);
        }

        public LevelSatisfactionType GetSelectedMood()
        {
           var type = Types
                .FirstOrDefault(x => x.IsSelected);
           if (type == null)
           {
             return  LevelSatisfactionType.Good;
           }

           return type.Type;
        }


        private async void UploadFiles(IBrowserFile file)
        {
            await InvokeAsync(async () =>
            {
                AttachedImgFile = null;
                if (file.Size > BlazorSetting.Avatar_LENGTH_LIMIT)
                {
                    throw new FailedOperation(@L["FileSoBig"]);
                }

                AttachedImgFile = file;
            }, ActionType.UploadFile);
        }
        
        public async Task OnChangedDate()
        {
            (Filter.StartDay, Filter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);
            await GetUsers();
        }
        
        async Task OnEnterKeyPressed(KeyboardEventArgs value)
        {

            if (value.Key == "Enter")
            {
                await GetUsers();
            }
        }

        public async Task ShowReviewListModal(List<UserReviewDto> reviews)
        {
            if (reviews == null)
            {
                NotifyMessage(NotificationSeverity.Warning,"Không có đánh giá", 4000);
                return;
            }
            Reviews = reviews;
            ReviewListModal.Show();
        }

        private async Task NavigateBack()
        {
            await JS.InvokeVoidAsync("history.back");
        }

        private async Task NavigateToPublicReviewDoctor(Guid id)
        {
            NavigationManager.NavigateTo($"/review/public-review-doctor/{id.ToString()}",true);
        }
    }
}