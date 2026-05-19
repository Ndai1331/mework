using Contract;
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_DVCLSs;
using WebClient.RequestHttp;

namespace WebClient.Service.QLDH_XML
{
    public class XML_DVCLSService : IXML_DVCLSService
    {
        public async Task<ApiResponseBase<List<XML_DVCLSDto>>> GetListAsync(XMLFilterPagingDto filter)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<List<XML_DVCLSDto>>>("XML_DVCLS/get-list", filter);
        }

        public async Task<XML_DVCLSDto> CreateAsync(CreateUpdateXML_DVCLSDto input)
        {
            return await RequestClient.PostAPIAsync<XML_DVCLSDto>("XML_DVCLS",input);
        }

        public async  Task<XML_DVCLSDto> UpdateAsync(CreateUpdateXML_DVCLSDto input, string malk)
        {
            return await RequestClient.PutAPIAsync<XML_DVCLSDto>($"XML_DVCLS/{malk}",input);
        }

        public async Task DeleteAsync(string malk)
        {
            await RequestClient.DeleteAPIAsync<Task>($"XML_DVCLS/{malk}");
        }
    }
}