using Contract.QLDH_XML.XML_CHECKINs;
using Domain.QLDH_Entities;

namespace Contract.QLDH_XML.XML_KQ_KSKs
{
    public interface IXML_KQ_KSKService
    {
        Task<XML_KQ_KSKDto> CreateAsync(CreateUpdateXML_KQ_KSKDto input);
        Task<XML_KQ_KSKDto> UpdateAsync(CreateUpdateXML_KQ_KSKDto input,string malk);
        Task DeleteAsync(string malk);
        Task<ApiResponseBase<List<XML_KQ_KSKDto>>> GetListAsync(XMLFilterPagingDto filter);
        Task<ApiResponseBase<List<XML_RESULT_EXAMINATION>>> GetViewListAsync(XMLFilterPagingDto filter);
    }
}