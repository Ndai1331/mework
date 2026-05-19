using Contract.QLDH_XML.XML_CHECKINs;

namespace Contract.QLDH_XML.XML_DVCLSs
{
    public interface IXML_DVCLSService
    {
        Task<XML_DVCLSDto> CreateAsync(CreateUpdateXML_DVCLSDto input);
        Task<XML_DVCLSDto> UpdateAsync(CreateUpdateXML_DVCLSDto input,string malk);
        Task DeleteAsync(string malk);
        Task<ApiResponseBase<List<XML_DVCLSDto>>> GetListAsync(XMLFilterPagingDto filter);
    }
}