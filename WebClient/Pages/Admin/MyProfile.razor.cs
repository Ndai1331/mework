using Contract.Identity.UserManager;
using Core.Enum;
using Microsoft.AspNetCore.Components.Forms;
using WebClient.Exceptions;
using WebClient.Setting;

namespace WebClient.Pages.Admin
{
    public partial class MyProfile
    {
        public MudBlazor.Position Position { get; set; } = MudBlazor.Position.Left;
        public UserWithNavigationPropertiesDto UserDto { get; set; } =
            new UserWithNavigationPropertiesDto();
        private UpdateUserProfileRequestDto NewProfile = new UpdateUserProfileRequestDto();
        public NewUserPasswordDto NewPassword { get; set; } = new NewUserPasswordDto();
        public UpdateUserProfileRequestDto SignModel { get; set; } = new UpdateUserProfileRequestDto();

        private IBrowserFile AvatarFile { get; set; }
        private IBrowserFile SignImageFile { get; set; }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(
                    async () =>
                    {
                        await GetProfile();
                    },
                    ActionType.LoadData
                );
                StateHasChanged();
            }
        }

        public async Task GetProfile()
        {
            UserDto = await _userDtoManagerService.GetWithNavigationProperties(
                await GetUserIdAsync()
            );
            NewProfile = ObjectMapper.Map<UserDto, UpdateUserProfileRequestDto>(UserDto.User);
        }

        public async Task SaveSignConfig()
        {
            await InvokeAsync(
                async () =>
                {
                    if (SignImageFile != null)
                    {
                        var uploadedFile = await _uploadService.UploadUserSignImage(SignImageFile);
                        NewProfile.SignImgageUrl = uploadedFile.URL;
                    }
                    NewProfile.SignKey = UserDto.User.SignKey;
                    NewProfile.SignSecrect = UserDto.User.SignSecrect;

                    await _userDtoManagerService.UpdateProfile(NewProfile);
                    _navigationManager.NavigateTo(_navigationManager.Uri, true);
                },
                ActionType.Update,
                true
            );
        }

        public async Task ResetPassword()
        {
            await InvokeAsync(
                async () =>
                {
                    NewPassword.UserName = await GetUserNameAsync();
                    await _userDtoManagerService.SetNewPasswordAsync(NewPassword);
                },
                ActionType.Reset,
                true
            );

            NewPassword = new NewUserPasswordDto();
        }

        public async Task UpdateProfile()
        {
            await InvokeAsync(
                async () =>
                {
                    if (AvatarFile != null)
                    {
                        var uploadedFile = await _uploadService.UploadUserAvatar(AvatarFile);
                        NewProfile.AvatarURL = uploadedFile.URL;
                    }

                    await _userDtoManagerService.UpdateProfile(NewProfile);
                    _navigationManager.NavigateTo(_navigationManager.Uri, true);
                },
                ActionType.Update,
                true
            );
        }

        private async void UploadFiles(IBrowserFile file)
        {
            await InvokeAsync(
                async () =>
                {
                    AvatarFile = null;
                    if (file.Size > BlazorSetting.Avatar_LENGTH_LIMIT)
                    {
                        throw new FailedOperation(@L["FileSoBig"]);
                    }

                    AvatarFile = file;
                },
                ActionType.UploadFile
            );
        }

        private async void UploadSignImageFiles(IBrowserFile file)
        {
            await InvokeAsync(
                async () =>
                {
                    SignImageFile = null;
                    if (file.Size > BlazorSetting.Avatar_LENGTH_LIMIT)
                    {
                        throw new FailedOperation(@L["FileSoBig"]);
                    }

                    SignImageFile = file;
                },
                ActionType.UploadFile
            );
        }
    }
}
