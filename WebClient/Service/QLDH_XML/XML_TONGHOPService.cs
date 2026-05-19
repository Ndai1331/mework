using Contract;
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_TONGHOPs;
using WebClient.RequestHttp;

namespace WebClient.Service.QLDH_XML
{
    public class XML_TONGHOPService : IXML_TONGHOPService
    {
        public async Task<ApiResponseBase<List<XML_TONGHOPDto>>> GetListAsync(XMLFilterPagingDto filter)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<List<XML_TONGHOPDto>>>("XML_TONGHOP/get-list", filter);
        }

        public async Task<XML_TONGHOPDto> CreateAsync(CreateUpdateXML_TONGHOPDto input)
        {
            return await RequestClient.PostAPIAsync<XML_TONGHOPDto>("XML_TONGHOP",input);
        }

        public async  Task<XML_TONGHOPDto> UpdateAsync(CreateUpdateXML_TONGHOPDto input, string malk)
        {
            return await RequestClient.PutAPIAsync<XML_TONGHOPDto>($"XML_TONGHOP/{malk}",input);
        }

        public async Task DeleteAsync(string malk)
        {
            await RequestClient.DeleteAPIAsync<Task>($"XML_TONGHOP/{malk}");
        }
    }
}