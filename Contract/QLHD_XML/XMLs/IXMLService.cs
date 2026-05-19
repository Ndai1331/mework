using Contract.QLDH_XML.XML_BNNs;
using Contract.QLDH_XML.XMLs;
using Contract.Statistics;

namespace Contract.QLHD_XML.XMLs
{
    public interface IXMLService
    {
        Task<ApiResponseBase<XMLDashboardDto>> GetDashboardService(StatisticFilter input);
    }
}