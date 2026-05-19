
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_THUOCs;
using Microsoft.AspNetCore.Components;
using Radzen;

namespace WebClient.Pages.Client
{
    public partial class Examination_THUOC_History
    {
        [Parameter]
        public string? UserCode { get; set; }
        [Parameter]
        public string? MaLK { get; set; }
        bool IsLoading { get; set; } = true;


        public List<XML_THUOCDto> Thuocs = new List<XML_THUOCDto>();
        public XML_CHECKINDto Checkin = new XML_CHECKINDto();
        public XMLFilterPagingDto Filter = new XMLFilterPagingDto();
        protected override async Task OnInitializedAsync()
        {

        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                Filter.MA_LK = MaLK;
                await GetThongTinBN();
                await GetDataThuoc();
                IsLoading = false;
                StateHasChanged();
            }
        }
        public async Task GetDataThuoc()
        {
            Filter.MA_BN = string.Empty;
            Filter.MA_LK = MaLK;
            var result = await _xmlThuocService.GetListAsync(Filter);
            if (result.IsSuccess)
            {
                Thuocs = result.Data;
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