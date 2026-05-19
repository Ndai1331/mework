using Core.Enum;
using System.ComponentModel.DataAnnotations;

namespace Domain.QLDH_Entities
{
    public class XML_KSK
    {
        public XML_KSK()
        {
            STT = 0;
        }

        [MaxLength(100)]
        public string MA_LK { get; set; }
        public int? STT { get; set; }
        public string? MA_BN { get; set; }
        public string? HO_TEN { get; set; }
        public string? NGAY_SINH { get; set; }
        public int? GIOI_TINH { get; set; }
        public string? MA_HOP_DONG_KSK { get; set; }
        public string? SO_HO_SO { get; set; }
        public string? NGAY_KHAM { get; set; }
        public string? FILE_URL { get; set; }
    }

}
