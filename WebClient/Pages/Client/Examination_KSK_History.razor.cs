
using Contract.QLDH_XML.XML_BNNs;
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_DVCLSs;
using Contract.QLDH_XML.XML_KQ_KSKs;
using Contract.QLDH_XML.XML_KSKs;
using Microsoft.AspNetCore.Components;
using Radzen;

namespace WebClient.Pages.Client
{
    public partial class Examination_KSK_History 
    {
        [Parameter]
        public string? UserCode { get; set; }
        [Parameter]
        public string? MaLK { get; set; }
        bool IsLoading { get; set; } = true;


        public XML_KQ_KSKDto KSKKQDto = new XML_KQ_KSKDto();
        public XML_KSKDto KSKDto = new XML_KSKDto();
        public List<XML_DVCLSDto> DVCLSs = new List<XML_DVCLSDto>();
        public XML_BNNDto BNN = new XML_BNNDto();
        public XMLFilterPagingDto Filter = new XMLFilterPagingDto();
        protected override async Task OnInitializedAsync()
        {

        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                Filter.MA_LK = MaLK;
                await GetKsks();
                await GetDVCLSs();
                IsLoading = false;
                StateHasChanged();
            }
        }
        public async Task GetKsks()
        {
            Filter.MA_BN = string.Empty;
            Filter.MA_LK = MaLK;
            var resultKSK = await _xmlKSKService.GetListAsync(Filter);
            var resultKSKKQ = await _xMLKQKSKServiceService.GetListAsync(Filter);
            if (resultKSK.IsSuccess)
            {
                //KSKDtos = resultKSK.Data;
                KSKDto = resultKSK.Data.FirstOrDefault() != null ? resultKSK.Data.FirstOrDefault() : new XML_KSKDto();
            }
            if (resultKSKKQ.IsSuccess)
            {
                KSKKQDto = resultKSKKQ.Data.FirstOrDefault() != null ? resultKSKKQ.Data.FirstOrDefault() : new XML_KQ_KSKDto();
            }

            var resultBNN = await _xmlBNNService.GetListAsync(Filter);
            if (resultBNN.IsSuccess)
            {
                BNN = resultBNN.Data.FirstOrDefault() != null ? resultBNN.Data.FirstOrDefault() : new XML_BNNDto();
            }
        }

        public async Task GetDVCLSs()
        {
            Filter.MA_BN = string.Empty;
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
    }
}