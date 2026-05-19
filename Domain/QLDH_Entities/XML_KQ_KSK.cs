using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;

namespace Domain.QLDH_Entities
{
    public class XML_KQ_KSK
    {
        public XML_KQ_KSK()
        {
            STT = 0;
        }

        [MaxLength(100)]
        public string MA_LK { get; set; }
        public int? STT { get; set; }
        public decimal? CHIEU_CAO { get; set; }
        public decimal? CAN_NANG { get; set; }
        public decimal? MACH { get; set; }
        public decimal? HUYET_AP_TAM_TRUONG { get; set; }
        public decimal? HUYET_AP_TAM_THU { get; set; }
        public decimal? NHIET_DO { get; set; }
        public decimal? NHIP_THO { get; set; }
        public string? TUAN_HOAN { get; set; }
        public string? HO_HAP { get; set; }
        public string? TIEU_HOA { get; set; }
        public string? NOI_TIET { get; set; }
        public string? CXK { get; set; }
        public string? THAN_KINH { get; set; }
        public string? TAM_THAN { get; set; }
        public string? DA_LIEU { get; set; }
        public string? THAN_TN { get; set; }
        public string? NGOAI_KHOA { get; set; }
        public string? MAT { get; set; }
        public string? TMH { get; set; }
        public string? RHM { get; set; }
        public string? SAN { get; set; }
        public string? VLTL_PHCN { get; set; }
        public string? YHCT { get; set; }
        public string? DINH_DUONG { get; set; }
        public string? CDHA_TDCN { get; set; }
        public string? XN_MAU { get; set; }
        public string? XN_NUOC_TIEU { get; set; }
        public string? XN_KHAC { get; set; }
        public string? PHAN_LOAI_SK { get; set; }
        public string? BENH_TAT { get; set; }
        public string? HUONG_GIAI_QUYET { get; set; }
        public string? NGAY_KET_LUAN { get; set; }
        public string? BS_KET_LUAN { get; set; }
        public string? FILE_URL { get; set; }

        [NotMapped]
        public DateTime? NGAY_KET_LUAN_VALUE
        {
            get
            {
                if (!string.IsNullOrEmpty(NGAY_KET_LUAN))
                {
                    if (DateTime.TryParseExact(NGAY_KET_LUAN, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime outValue))
                    {
                        return outValue;
                    }
                }
                return new Nullable<DateTime>();
            }
        }
    }

}
