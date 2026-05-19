using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_DVCLSs;
using Contract.QLDH_XML.XML_KQ_KSKs;
using Contract.QLDH_XML.XML_KSKs;
using Contract.QLDH_XML.XML_THUOCs;
using Contract.WebMenus;

namespace Website.Models.ResponseModels
{
    public class CheckinResponseModel
    {
        public List<XML_CHECKINDto>? Items { get; set; }
    }

    public class KSKResponseModel
    {
        public string MaLK { set; get; }
        public XML_KSKDto KSKDto { get; set; }
        public XML_KQ_KSKDto KSKKQDto { get; set; }
    }
    public class ThuocResponseModel
    {
        public XML_CHECKINDto Checkin { get; set; }
        public List<XML_THUOCDto> Thuocs { get; set; }
    }

    public class DVCLSResponseModel
    {
        public XML_CHECKINDto Checkin { get; set; }
        public List<XML_DVCLSDto> DVCLSs { get; set; }
    }
}
