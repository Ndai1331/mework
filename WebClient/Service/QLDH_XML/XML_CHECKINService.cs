using Contract;
using Contract.QLDH_XML.XML_CHECKINs;
using Domain.QLDH_Entities;
using WebClient.RequestHttp;

namespace WebClient.Service.QLDH_XML
{
    public class XML_CHECKINService : IXML_CHECKINService
    {
        public async Task<ApiResponseBase<List<XML_CHECKINDto>>> GetListAsync(XMLFilterPagingDto filter)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<List<XML_CHECKINDto>>>("XML_CHECKIN/get-list", filter);
        }

        public async Task<ApiResponseBase<List<XML_CHECKINDto>>> GetListByDeviceIdAsync(XMLFilterPagingDto filter)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<List<XML_CHECKINDto>>>("XML_CHECKIN/get-list-deviceId", filter);
        }

        public async Task<ApiResponseBase<List<XML_RESULT_EXAMINATION>>> GetViewListAsync(XMLFilterPagingDto filter)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<List<XML_RESULT_EXAMINATION>>>("XML_CHECKIN/get-view-list", filter);
        }
        public async Task<XML_CHECKINDto> CreateAsync(CreateUpdateXML_CHECKINDto input)
        {
            return await RequestClient.PostAPIAsync<XML_CHECKINDto>("XML_CHECKIN",input);
        }

        public async  Task<XML_CHECKINDto> UpdateAsync(CreateUpdateXML_CHECKINDto input, string malk)
        {
            return await RequestClient.PutAPIAsync<XML_CHECKINDto>($"XML_CHECKIN/{malk}",input);
        }

        public async Task DeleteAsync(string malk)
        {
            await RequestClient.DeleteAPIAsync<Task>($"XML_CHECKIN/{malk}");
        }
    }
}