using Core.Enum;
using Blazorise;
using Contract.MissonTasks;
using Contract.AppConfigs;
using WebClient.Service.JS;
using WebClient.Setting;

namespace WebClient.Pages.Admin
{
    public partial class Home
    {
        public string HeaderTitle = "Home";
        public bool IsLoading { get; set; } = true;
        public string UserName { set; get; }



        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    await GetAppConfig();
                    HeaderTitle = L["Home"];
                    await Init();
                    IsLoading = false;
                    StateHasChanged();
                }
                    , ActionType.LoadData);

            }
        }
        public async Task GetAppConfig()
        {
            var config = await _appConfigService.GetAppliedConfigAsync();
            BlazorSetting.Code = config?.Code;
        
        }
        public async Task Init()
        {
         
            UserName = await GetUserName_Times_viewfile();
            var userId = await GetUserIdAsync();


        }
        public MudBlazor.Color SetColorByStatus(ScheduleStatus status)
        {
            switch (status)
            {
                case ScheduleStatus.Anticipation:
                    {
                        return MudBlazor.Color.Primary;
                    }

                case ScheduleStatus.Cancel:
                    {
                        return MudBlazor.Color.Error;
                    }

                case ScheduleStatus.Finish:
                    {
                        return MudBlazor.Color.Success;
                    }

                case ScheduleStatus.Issuing:
                    {
                        return MudBlazor.Color.Info;
                    }
            }

            return MudBlazor.Color.Tertiary;
        }
    }
}