using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;

namespace Domain.QLDH_Entities
{
    public class XML_TONGHOP
    {
        public XML_TONGHOP()
        {
            STT = 0;
        }

        public string MA_LK { get; set; }
        public int? STT { get; set; }
        public string? MA_BN { get; set; }
        public string? HO_TEN { get; set; }
        public string? SO_CCCD { get; set; }
        public string? NGAY_SINH { get; set; }
        public int? GIOI_TINH { get; set; }
        public string? MA_QUOCTICH { get; set; }
        public string? MA_DANTOC { get; set; }
        public string? MA_NGHE_NGHIEP { get; set; }
        public string? DIA_CHI { get; set; }
        public string? MATINH_CU_TRU { get; set; }
        public string? MAHUYEN_CU_TRU { get; set; }
        public string? MAXA_CU_TRU { get; set; }
        public string? DIEN_THOAI { get; set; }
        public string MA_THE_BHYT { get; set; }
        public string MA_DKBD { get; set; }
        public string GT_THE_TU { get; set; }
        public string GT_THE_DEN { get; set; }
        public string? NGAY_MIEN_CCT { get; set; }
        public string? LY_DO_VV { get; set; }
        public string? LY_DO_VNT { get; set; }
        public string? MA_LY_DO_VNT { get; set; }
        public string? CHAN_DOAN_VAO { get; set; }
        public string? CHAN_DOAN_RV { get; set; }
        public string? MA_BENH_CHINH { get; set; }
        public string? MA_BENH_KT { get; set; }
        public string? MA_BENH_YHCT { get; set; }
        public string? MA_PTTT_QT { get; set; }
        public string? MA_DOITUONG_KCB { get; set; }
        public string? MA_NOI_DI { get; set; }
        public string? MA_NOI_DEN { get; set; }
        public string? MA_TAI_NAN { set; get; }
        public string? NGAY_VAO { get; set; }
        public string? NGAY_VAO_NOI_TRU { get; set; }
        public string? NGAY_RA { get; set; }
        public string? GIAY_CHUYEN_TUYEN { get; set; }
        public decimal? SO_NGAY_DTRI { set; get; }
        public string? PP_DIEU_TRI { get; set; }
        public decimal? KET_QUA_DTRI { set; get; }
        public decimal? MA_LOAI_RV { set; get; }
        public string? GHI_CHU { get; set; }
        public string? NGAY_TTOAN { get; set; }

        public decimal? T_THUOC { set; get; }
        public decimal? T_VTYT { set; get; }
        public decimal? T_TONGCHI_BV { set; get; }
        public decimal? T_TONGCHI_BH { set; get; }
        public decimal? T_BNTT { set; get; }
        public decimal? T_BNCCT { set; get; }
        public decimal? T_BHTT { set; get; }
        public decimal? T_NGUONKHAC { set; get; }
        public decimal? T_BHTT_GDV { set; get; }
        public decimal? NAM_QT { set; get; }
        public decimal? THANG_QT { set; get; }
        public string? MA_LOAI_KCB { set; get; }
        public string? MA_KHOA { set; get; }
        public string? MA_CSKCB { set; get; }
        public string? MA_KHUVUC { set; get; }
        public string? CAN_NANG { set; get; }
        public string? CAN_NANG_CON { set; get; }
        public string? NAM_NAM_LIEN_TUC { set; get; }
        public string? NGAY_TAI_KHAM { set; get; }
        public string? MA_HSBA { set; get; }
        public string? MA_TTDV { set; get; }
        public string? DU_PHONG { set; get; }
        public string? FILE_URL { set; get; }

        [NotMapped]
        public DateTime? NGAY_VAO_VALUE
        {
            get
            {
                if (!string.IsNullOrEmpty(NGAY_VAO))
                {
                    if (DateTime.TryParseExact(NGAY_VAO, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime outValue))
                    {
                        return outValue;
                    }
                }
                return new Nullable<DateTime>();
            }
        }
    }
}