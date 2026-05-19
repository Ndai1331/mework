using Contract.QLDH_XML.XML_CHECKINs;

namespace Contract.QLDH_XML.XML_KSKs
{
    public interface IXML_KSKService
    {
        Task<XML_KSKDto> CreateAsync(CreateUpdateXML_KSKDto input);
        Task<XML_KSKDto> UpdateAsync(CreateUpdateXML_KSKDto input,string malk);
        Task DeleteAsync(string malk);
        Task<ApiResponseBase<List<XML_KSKDto>>> GetListAsync(XMLFilterPagingDto filter);
    }
}