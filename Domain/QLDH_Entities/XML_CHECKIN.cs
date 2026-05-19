using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;

namespace Domain.QLDH_Entities
{
    public class XML_CHECKIN
    {
        public XML_CHECKIN()
        {
            STT = 0;
        }

        [Key]
        public string? MA_LK { get; set; }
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

        [NotMapped]
        public DateTime? NGAY_VAO_VALUE
        {
            get
            {
                if (!string.IsNullOrEmpty(NGAY_VAO))
                {
                    if(DateTime.TryParseExact(NGAY_VAO, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime outValue))
                    {
                        return outValue;
                    }
                }
                return new Nullable<DateTime>();
            }
        }

        [NotMapped]
        public int? CountDVCLS
        {
            get; set;
        }
        [NotMapped]
        public int? CountThuoc
        {
            get;set;
        }
    }
}