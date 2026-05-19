using Contract.QLDH_XML.XML_CHECKINs;

namespace Contract.QLDH_XML.XML_THUOCs
{
    public interface IXML_THUOCService
    {
        Task<XML_THUOCDto> CreateAsync(CreateUpdateXML_THUOCDto input);
        Task<XML_THUOCDto> UpdateAsync(CreateUpdateXML_THUOCDto input,string malk);
        Task DeleteAsync(string malk);
        Task<ApiResponseBase<List<XML_THUOCDto>>> GetListAsync(XMLFilterPagingDto filter);
    }
}