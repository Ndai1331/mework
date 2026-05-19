using Domain.QLDH_Entities;

namespace Contract.QLDH_XML.XML_CHECKINs
{
    public interface IXML_CHECKINService
    {
        Task<XML_CHECKINDto> CreateAsync(CreateUpdateXML_CHECKINDto input);
        Task<XML_CHECKINDto> UpdateAsync(CreateUpdateXML_CHECKINDto input,string malk);
        Task DeleteAsync(string malk);
        Task<ApiResponseBase<List<XML_CHECKINDto>>> GetListAsync(XMLFilterPagingDto filter);
        Task<ApiResponseBase<List<XML_CHECKINDto>>> GetListByDeviceIdAsync(XMLFilterPagingDto filter);
    }
}