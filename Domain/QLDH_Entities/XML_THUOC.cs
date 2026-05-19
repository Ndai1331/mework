using System.ComponentModel.DataAnnotations;

namespace Domain.QLDH_Entities
{
    public class XML_THUOC
    {
        public XML_THUOC()
        {
            STT = 0;
        }

        [MaxLength(100)]
        public string MA_LK { get; set; }
        public int? STT { get; set; }
        public string? MA_THUOC { get; set; }
        public string? MA_PP_CHEBIEN { get; set; }
        public string? MA_CSKCB_THUOC { get; set; }
        public decimal? MA_NHOM { get; set; }
        public string? TEN_THUOC { get; set; }
        public string? DON_VI_TINH { get; set; }
        public string? HAM_LUONG { get; set; }
        public string? DUONG_DUNG { get; set; }
        public string? DANG_BAO_CHE { get; set; }
        public string? LIEU_DUNG { get; set; }
        public string? CACH_DUNG { get; set; }
        public string? SO_DANG_KY { get; set; }
        public string? TT_THAU { get; set; }
        public decimal? PHAM_VI { get; set; }
        public decimal? TYLE_TT_BH { get; set; }
        public decimal? SO_LUONG { get; set; }
        public decimal? DON_GIA { get; set; }
        public decimal? THANH_TIEN_BV { get; set; }
        public decimal? THANH_TIEN_BH { get; set; }
        public decimal? T_NGUONKHAC_NSNN { get; set; }
        public decimal? T_NGUONKHAC_VTNN { get; set; }
        public decimal? T_NGUONKHAC_VTTN { get; set; }
        public decimal? T_NGUONKHAC_CL { get; set; }
        public decimal? T_NGUONKHAC { get; set; }
        public decimal? MUC_HUONG { get; set; }
        public decimal? T_BNTT { get; set; }
        public decimal? T_BNCCT { get; set; }
        public decimal? T_BHTT { get; set; }
        public string? MA_KHOA { get; set; }
        public string? MA_BAC_SI { get; set; }
        public string? MA_DICH_VU { get; set; }
        public string? NGAY_YL { get; set; }
        public decimal? MA_PTTT { get; set; }
        public decimal? NGUON_CTRA { get; set; }
        public decimal? VET_THUONG_TP { get; set; }
        public string? DU_PHONG { get; set; }
        public string FILE_URL { get; set; }
    }

}
