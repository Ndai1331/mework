using Contract;
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_KSKs;
using WebClient.RequestHttp;

namespace WebClient.Service.QLDH_XML
{
    public class XML_KSKService : IXML_KSKService
    {
        public async Task<ApiResponseBase<List<XML_KSKDto>>> GetListAsync(XMLFilterPagingDto filter)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<List<XML_KSKDto>>>("XML_KSK/get-list", filter);
        }

        public async Task<XML_KSKDto> CreateAsync(CreateUpdateXML_KSKDto input)
        {
            return await RequestClient.PostAPIAsync<XML_KSKDto>("XML_KSK",input);
        }

        public async  Task<XML_KSKDto> UpdateAsync(CreateUpdateXML_KSKDto input, string malk)
        {
            return await RequestClient.PutAPIAsync<XML_KSKDto>($"XML_KSK/{malk}",input);
        }

        public async Task DeleteAsync(string malk)
        {
            await RequestClient.DeleteAPIAsync<Task>($"XML_KSK/{malk}");
        }
    }
}