
using Contract.AppConfigs;
using Contract.QLDH_XML.XML_CHECKINs;
using Microsoft.AspNetCore.Components;
using Radzen;
using Contract.Identity.UserManager;
using Volo.Abp.Users;

namespace WebClient.Pages.Client
{
    public partial class ExaminationHistory 
    {
        [Parameter]
        public string? UserCode { get; set; }
        public string? ContentMessage { get; set; }
        public Guid? CurrentUserId { get; set; }

        public List<XML_CHECKINDto> Checkins = new List<XML_CHECKINDto>();
        public XMLFilterPagingDto Filter = new XMLFilterPagingDto();
        protected override async Task OnInitializedAsync()
        {

        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {

                var authstate = await GetAuthenticationStateAsync.GetAuthenticationStateAsync();
                var user = authstate.User;

                CurrentUserId = Guid.TryParse(user.Claims.FirstOrDefault(x => x.Type.EndsWith("primarysid"))?.Value ?? string.Empty, out Guid loginUser) ? loginUser : null;
                if(CurrentUserId != null)
                {
                    await GetCheckIns();
                }
                else
                {
                    ContentMessage = "Vui lòng đăng nhập để xem nội dung";
                }
                    

                StateHasChanged();
            }
        }
        public async Task GetCheckIns()
        {
            Filter.MA_BN = UserCode;
            var result = await _checkinService.GetListByDeviceIdAsync(Filter);
            if (result.IsSuccess)
            {
                Checkins = result.Data;
            }
            else
            {
                NotifyMessage(NotificationSeverity.Error, result.Message, 4000);
            }

            if(Checkins == null || Checkins.Count == 0)
            {
                ContentMessage = "Không tìm thấy thông tin";
            }
        }

        async Task GotoDetail_KSKBNN(string MaLK)
        {
            _navigationManager.NavigateTo($"/company-result-examinations/KSKBNN/{MaLK}");
        }
        async Task GotoDetail_TH(string MaLK)
        {
            _navigationManager.NavigateTo($"/company-result-examinations/TH/{MaLK}");
        }
        async Task GotoDetail_DT(string MaLK)
        {
            _navigationManager.NavigateTo($"/company-result-examinations/THUOC/{MaLK}");
        }
        async Task GotoDetail_CLS(string MaLK)
        {
            _navigationManager.NavigateTo($"/company-result-examinations/DVCLS/{MaLK}");
        }
    }
}