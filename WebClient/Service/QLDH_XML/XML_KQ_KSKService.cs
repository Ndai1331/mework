using Contract;
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_KQ_KSKs;
using Domain.QLDH_Entities;
using WebClient.RequestHttp;

namespace WebClient.Service.QLDH_XML
{
    public class XML_KQ_KSKService : IXML_KQ_KSKService
    {
        public async Task<ApiResponseBase<List<XML_KQ_KSKDto>>> GetListAsync(XMLFilterPagingDto filter)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<List<XML_KQ_KSKDto>>>("XML_KQ_KSK/get-list", filter);
        }

        public async Task<ApiResponseBase<List<XML_RESULT_EXAMINATION>>> GetViewListAsync(XMLFilterPagingDto filter)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<List<XML_RESULT_EXAMINATION>>>("XML_KQ_KSK/get-view-list", filter);
        }

        public async Task<XML_KQ_KSKDto> CreateAsync(CreateUpdateXML_KQ_KSKDto input)
        {
            return await RequestClient.PostAPIAsync<XML_KQ_KSKDto>("XML_KQ_KSK",input);
        }

        public async  Task<XML_KQ_KSKDto> UpdateAsync(CreateUpdateXML_KQ_KSKDto input, string malk)
        {
            return await RequestClient.PutAPIAsync<XML_KQ_KSKDto>($"XML_KQ_KSK/{malk}",input);
        }

        public async Task DeleteAsync(string malk)
        {
            await RequestClient.DeleteAPIAsync<Task>($"XML_KQ_KSK/{malk}");
        }
    }
}