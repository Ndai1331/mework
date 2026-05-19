using Contract.QLDH_XML.XML_CHECKINs;
using Microsoft.AspNetCore.Components;
using Radzen;

namespace WebClient.Pages.Client
{
    public partial class ExaminationHistoryAdmin
    {
        [Parameter]
        public string? UserCode { get; set; }

        public List<XML_CHECKINDto> Checkins = new List<XML_CHECKINDto>();
        public XMLFilterPagingDto Filter = new XMLFilterPagingDto();
        protected override async Task OnInitializedAsync()
        {

        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await GetCheckIns();
                StateHasChanged();
            }
        }
        public async Task GetCheckIns()
        {
            Filter.MA_BN = UserCode;
            var result = await _checkinService.GetListAsync(Filter);
            if (result.IsSuccess)
            {
                Checkins = result.Data;
            }
            else
            {
                NotifyMessage(NotificationSeverity.Error, result.Message, 4000);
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