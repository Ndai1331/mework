using Contract.QLDH_XML.XML_CHECKINs;

namespace Contract.QLDH_XML.XML_BNNs
{
    public interface IXML_BNNService
    {
        Task<XML_BNNDto> CreateAsync(CreateUpdateXML_BNNDto input);
        Task<XML_BNNDto> UpdateAsync(CreateUpdateXML_BNNDto input,string malk);
        Task DeleteAsync(string malk);
        Task<ApiResponseBase<List<XML_BNNDto>>> GetListAsync(XMLFilterPagingDto filter);
    }
}