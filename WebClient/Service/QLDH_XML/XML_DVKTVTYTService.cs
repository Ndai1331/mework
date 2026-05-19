using Contract;
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_DVKTVTYTs;
using WebClient.RequestHttp;

namespace WebClient.Service.QLDH_XML
{
    public class XML_DVKTVTYTService : IXML_DVKTVTYTService
    {
        public async Task<ApiResponseBase<List<XML_DVKTVTYTDto>>> GetListAsync(XMLFilterPagingDto filter)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<List<XML_DVKTVTYTDto>>>("XML_DVKTVTYT/get-list", filter);
        }

        public async Task<XML_DVKTVTYTDto> CreateAsync(CreateUpdateXML_DVKTVTYTDto input)
        {
            return await RequestClient.PostAPIAsync<XML_DVKTVTYTDto>("XML_DVKTVTYT",input);
        }

        public async  Task<XML_DVKTVTYTDto> UpdateAsync(CreateUpdateXML_DVKTVTYTDto input, string malk)
        {
            return await RequestClient.PutAPIAsync<XML_DVKTVTYTDto>($"XML_DVKTVTYT/{malk}",input);
        }

        public async Task DeleteAsync(string malk)
        {
            await RequestClient.DeleteAPIAsync<Task>($"XML_DVKTVTYT/{malk}");
        }
    }
}