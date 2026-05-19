using Contract;
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_THUOCs;
using WebClient.RequestHttp;

namespace WebClient.Service.QLDH_XML
{
    public class XML_THUOCService : IXML_THUOCService
    {
        public async Task<ApiResponseBase<List<XML_THUOCDto>>> GetListAsync(XMLFilterPagingDto filter)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<List<XML_THUOCDto>>>("XML_THUOC/get-list", filter);
        }

        public async Task<XML_THUOCDto> CreateAsync(CreateUpdateXML_THUOCDto input)
        {
            return await RequestClient.PostAPIAsync<XML_THUOCDto>("XML_THUOC",input);
        }

        public async  Task<XML_THUOCDto> UpdateAsync(CreateUpdateXML_THUOCDto input, string malk)
        {
            return await RequestClient.PutAPIAsync<XML_THUOCDto>($"XML_THUOC/{malk}",input);
        }

        public async Task DeleteAsync(string malk)
        {
            await RequestClient.DeleteAPIAsync<Task>($"XML_THUOC/{malk}");
        }
    }
}