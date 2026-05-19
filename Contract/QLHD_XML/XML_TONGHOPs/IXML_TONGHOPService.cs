using Contract.QLDH_XML.XML_CHECKINs;

namespace Contract.QLDH_XML.XML_TONGHOPs
{
    public interface IXML_TONGHOPService
    {
        Task<XML_TONGHOPDto> CreateAsync(CreateUpdateXML_TONGHOPDto input);
        Task<XML_TONGHOPDto> UpdateAsync(CreateUpdateXML_TONGHOPDto input,string malk);
        Task DeleteAsync(string malk);
        Task<ApiResponseBase<List<XML_TONGHOPDto>>> GetListAsync(XMLFilterPagingDto filter);
    }
}