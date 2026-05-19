using Contract;
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_BNNs;
using WebClient.RequestHttp;
using Contract.QLHD_XML.XMLs;
using Contract.QLDH_XML.XMLs;
using Contract.Statistics;

namespace WebClient.Service.QLDH_XML
{
    public class XMLService : IXMLService
    {
        public async Task<ApiResponseBase<XMLDashboardDto>> GetDashboardService(StatisticFilter input)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<XMLDashboardDto>>("XML/dashboard", input);
        }
    }
}