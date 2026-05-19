using Contract;
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_DBCLSs;
using WebClient.RequestHttp;

namespace WebClient.Service.QLDH_XML
{
    public class XML_DBCLSService : IXML_DBCLSService
    {
        public async Task<ApiResponseBase<List<XML_DBCLSDto>>> GetListAsync(XMLFilterPagingDto filter)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<List<XML_DBCLSDto>>>("XML_DBCLS/get-list", filter);
        }

        public async Task<XML_DBCLSDto> CreateAsync(CreateUpdateXML_DBCLSDto input)
        {
            return await RequestClient.PostAPIAsync<XML_DBCLSDto>("XML_DBCLS",input);
        }

        public async  Task<XML_DBCLSDto> UpdateAsync(CreateUpdateXML_DBCLSDto input, string malk)
        {
            return await RequestClient.PutAPIAsync<XML_DBCLSDto>($"XML_DBCLS/{malk}",input);
        }

        public async Task DeleteAsync(string malk)
        {
            await RequestClient.DeleteAPIAsync<Task>($"XML_DBCLS/{malk}");
        }
    }
}