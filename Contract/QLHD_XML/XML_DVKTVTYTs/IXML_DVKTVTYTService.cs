using Contract.QLDH_XML.XML_CHECKINs;

namespace Contract.QLDH_XML.XML_DVKTVTYTs
{
    public interface IXML_DVKTVTYTService
    {
        Task<XML_DVKTVTYTDto> CreateAsync(CreateUpdateXML_DVKTVTYTDto input);
        Task<XML_DVKTVTYTDto> UpdateAsync(CreateUpdateXML_DVKTVTYTDto input,string malk);
        Task DeleteAsync(string malk);
        Task<ApiResponseBase<List<XML_DVKTVTYTDto>>> GetListAsync(XMLFilterPagingDto filter);
    }
}