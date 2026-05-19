using Contract;
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_BNNs;
using WebClient.RequestHttp;

namespace WebClient.Service.QLDH_XML
{
    public class XML_BNNService : IXML_BNNService
    {
        public async Task<ApiResponseBase<List<XML_BNNDto>>> GetListAsync(XMLFilterPagingDto filter)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<List<XML_BNNDto>>>("XML_BNN/get-list", filter);
        }

        public async Task<XML_BNNDto> CreateAsync(CreateUpdateXML_BNNDto input)
        {
            return await RequestClient.PostAPIAsync<XML_BNNDto>("XML_BNN",input);
        }

        public async  Task<XML_BNNDto> UpdateAsync(CreateUpdateXML_BNNDto input, string malk)
        {
            return await RequestClient.PutAPIAsync<XML_BNNDto>($"XML_BNN/{malk}",input);
        }

        public async Task DeleteAsync(string malk)
        {
            await RequestClient.DeleteAPIAsync<Task>($"XML_BNN/{malk}");
        }
    }
}