using System.Threading.Tasks;
using Blazored.LocalStorage;
using Core.Enum;

namespace WebClient.Pages.Admin
{
    public partial class Logout
    {


        protected override async Task OnInitializedAsync()
        {
            await InvokeAsync( async () =>
            {
                _navigationManager.NavigateTo("/login");

                var savedToken = await localStorage.GetItemAsync<string>("my-access-token");
                var deviceId = await localStorage.GetItemAsync<string>("my-deviceid");

                _userManagerService.LogOutAndRemoveUserToken(new Contract.Identity.UserManager.WebisteUserLogOutModel()
                {
                    AccessToken = savedToken,
                    DeviceId = deviceId != null ? deviceId  : string.Empty
                });
            }, ActionType.SignOut, true);
  
        }

    }
}