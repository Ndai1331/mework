using System.ComponentModel.DataAnnotations.Schema;

namespace Contract.QLDH_XML.XML_CHECKINs
{
    public class XML_CHECKINDto
    {
        public string? MA_LK { get; set; }
        public int? CountDVCLS
        {
            get; set;
        } = 0;
        public int? CountThuoc
        {
            get; set;
        } = 0;

        public int? STT { get; set; }
        public string? MA_BN { get; set; }
        public string? HO_TEN { get; set; }
        public string? SO_CCCD { get; set; }
        public string? NGAY_SINH { get; set; }
        public int? GIOI_TINH { get; set; }
        public string? MA_THE_BHYT { get; set; }
        public string? GT_THE_TU { get; set; }
        public string? GT_THE_DEN { get; set; }
        public decimal? MA_DOI_TUONG_KCB { get; set; }
        public string? NGAY_VAO { get; set; }
        public string? MA_LOAI_KCB { get; set; }
        public string? MA_CSKCB { get; set; }
        public string? MA_DICH_VU { get; set; }
        public string? TEN_DICH_VU { get; set; }
        public string? NGAY_Y_LENH { get; set; }
        public string? FILE_URL { set; get; }
    }
}