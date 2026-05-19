using Contract.DoctorInfos;
using Contract.Identity.UserManager;
using Contract.UserReviews;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Radzen;
using WebClient.Exceptions;
using WebClient.Models;
using WebClient.Service.DoctorInfos;
using WebClient.Service.Upload;
using WebClient.Service.UserReviews;
using WebClient.Service.Users;
using WebClient.Setting;

namespace WebClient.Pages.Admin.Reviews
{
    public partial class PublicReview 
    {
        [Inject]
        private UserReviewService UserReviewService { get; set; }
        [Inject]
        private UserManagerService UserManagerService { get; set; }
        [Inject]
        private UploadService UploadService { get; set; }
        [Inject]
        private DoctorInfoService DoctorWithNavService { get; set; }
        [Inject]
        private NavigationManager NavigationManager { get; set; }
        
        [Parameter]
        public string Id { get; set; }
        public Guid ReviewedPersonId { get; set; } 
        public Guid UserLoginId { get; set; }  = Guid.Empty;
        public CreateUpdateUserReviewDto NewReview { get; set; } = new();
        private IBrowserFile AttachedImgFile { get; set; }
        public List<MoodType> Types = new();
        public DoctorInfoWithNavigationDto DoctorWithNav { get; set; } = new();
        public bool IsLoading {     set;get;} = false;
        public bool IsDisable { get {
            if(DoctorWithNav != null && DoctorWithNav.User == null)
            {
                return true;
            }
            if(DoctorWithNav.User.Id == UserLoginId)
            {
                return true;
            }
            if(NewReview.LevelSatisfaction == null)
            {
                return true;
            }
            return false;
        } } 
        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                try
                {
                    IsLoading = true;
                    if(string.IsNullOrEmpty(Id))
                    {
                        NotifyMessage(NotificationSeverity.Warning,"Không tìm thấy bác sĩ để đánh giá", 4000);
                        return;
                    }
                    UserLoginId = await GetUserIdAsync();
                    ReviewedPersonId = Guid.Parse(Id);
                    await GetDoctorDetailAsync(ReviewedPersonId);
                    await Init(DoctorWithNav.User);
                    ConfigButtonGroup();
                }
                catch(Exception ex)
                {
                    NotifyMessage(NotificationSeverity.Error,ex.Message, 4000);
                }
                finally
                {
                    IsLoading = false;
                    StateHasChanged();
                }
            }
        }

        public async Task Init(UserDto reviewedPerson)
        {
            NewReview = new CreateUpdateUserReviewDto();
            AttachedImgFile = null;
            NewReview.ReviewedPersonId = reviewedPerson.Id;
            NewReview.ReviewerId = UserLoginId;
            
            if (NewReview.ReviewedPersonId == NewReview.ReviewerId)
            {
                NotifyMessage(NotificationSeverity.Warning,"Bạn không thể tự đánh giá chính mình", 4000);
                return;
            }
        }


        public async Task GetDoctorDetailAsync(Guid id)
        {
            DoctorWithNav = null;
            if (id != Guid.Empty)
                DoctorWithNav = await DoctorWithNavService.GetWithNavigationPropertiesByUserId(id);
        }

        

        public async Task CreateReview()
        {
            try
            {    
                if (AttachedImgFile != null)
                {
                    var uploadedFile = await UploadService.UploadUserAvatar(AttachedImgFile);
                    NewReview.AttachedImageURL = uploadedFile.URL;
                }
                var result = await UserReviewService.CreateAsync(NewReview);
                if(result != null)
                {
                    NotifyMessage(NotificationSeverity.Success,"Gửi đánh giá thành công", 4000);
                    await Init(DoctorWithNav.User);
                }
                else
                {
                    NotifyMessage(NotificationSeverity.Error, "Có lỗi xảy ra khi gửi đánh giá vui lòng liên hệ quản trị", 4000);
                }   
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

           NewReview.LevelSatisfaction = item.Type;
           StateHasChanged();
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

        private async Task NavigateBackReviewList()
        {
            NavigationManager.NavigateTo("/review/doctor-list",true);
        }
    }
}