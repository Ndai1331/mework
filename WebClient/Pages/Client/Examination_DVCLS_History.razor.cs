
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_DVCLSs;
using Microsoft.AspNetCore.Components;
using Radzen;

namespace WebClient.Pages.Client
{
    public partial class Examination_DVCLS_History
    {
        [Parameter]
        public string? UserCode { get; set; }
        [Parameter]
        public string? MaLK { get; set; }
        bool IsLoading { get; set; } = true;
        public XML_CHECKINDto Checkin = new XML_CHECKINDto();
        public List<XML_DVCLSDto> DVCLSs = new List<XML_DVCLSDto>();
        public XMLFilterPagingDto Filter = new XMLFilterPagingDto();
        protected override async Task OnInitializedAsync()
        {

        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {

                await GetDVCLSs();
                IsLoading = false;
                StateHasChanged();
            }
        }
        public async Task GetDVCLSs()
        {
            Filter.MA_LK = MaLK;
            var result = await _xmlDVCLSService.GetListAsync(Filter);
            if (result.IsSuccess)
            {
                DVCLSs = result.Data;
            }
            else
            {
                NotifyMessage(NotificationSeverity.Error, result.Message, 4000);
            }
        }

        public async Task GetThongTinBN()
        {
            Filter.MA_BN = UserCode;
            var result = await _checkinService.GetListAsync(Filter);
            if (result.IsSuccess)
            {
                Checkin = result.Data.FirstOrDefault();
            }
            else
            {
                NotifyMessage(NotificationSeverity.Error, result.Message, 4000);
            }
        }

    }
}