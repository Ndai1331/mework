
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_DVCLSs;
using Contract.QLDH_XML.XML_THUOCs;
using Contract.QLDH_XML.XML_TONGHOPs;
using Microsoft.AspNetCore.Components;
using Radzen;

namespace WebClient.Pages.Client
{
    public partial class Examination_TONGHOP_History
    {
        [Parameter]
        public string? UserCode { get; set; }
        [Parameter]
        public string? MaLK { get; set; }
        bool IsLoading { get; set; } = true;


        public XML_TONGHOPDto TongHop = new XML_TONGHOPDto();
        public List<XML_DVCLSDto> DVCLSs = new List<XML_DVCLSDto>();
        public List<XML_THUOCDto> Thuocs = new List<XML_THUOCDto>();
        public List<XML_TONGHOPDto> TongHops = new List<XML_TONGHOPDto>();
        public XMLFilterPagingDto Filter = new XMLFilterPagingDto();
        protected override async Task OnInitializedAsync()
        {

        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                Filter.MA_BN = UserCode;
                Filter.MA_LK = MaLK;
                await GetDataTongHop();
                await GetDataThuoc();
                await GetDVCLSs();
                IsLoading = false;
                StateHasChanged();
            }
        }
        public async Task GetDataThuoc()
        {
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
        public async Task GetDVCLSs()
        {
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

        public async Task GetDataTongHop()
        {
            
            var result = await _xmlTongHopService.GetListAsync(Filter);
            if (result.IsSuccess)
            {
                TongHops = result.Data;
                TongHop = result.Data.FirstOrDefault() != null ? result.Data.FirstOrDefault() : new XML_TONGHOPDto();
            }
            else
            {
                NotifyMessage(NotificationSeverity.Error, result.Message, 4000);
            }
        }

    }
}