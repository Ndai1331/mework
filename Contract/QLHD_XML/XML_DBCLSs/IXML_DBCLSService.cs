using Contract.QLDH_XML.XML_CHECKINs;

namespace Contract.QLDH_XML.XML_DBCLSs
{
    public interface IXML_DBCLSService
    {
        Task<XML_DBCLSDto> CreateAsync(CreateUpdateXML_DBCLSDto input);
        Task<XML_DBCLSDto> UpdateAsync(CreateUpdateXML_DBCLSDto input,string malk);
        Task DeleteAsync(string malk);
        Task<ApiResponseBase<List<XML_DBCLSDto>>> GetListAsync(XMLFilterPagingDto filter);
    }
}