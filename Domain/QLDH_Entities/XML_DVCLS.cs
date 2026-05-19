using Core.Enum;
using System.ComponentModel.DataAnnotations;

namespace Domain.QLDH_Entities
{
    public class XML_DVCLS
    {
        public XML_DVCLS()
        {
            STT = 0;
        }

        [MaxLength(100)]
        public string MA_LK { get; set; }
        public int? STT { get; set; }
        public string? MA_DICH_VU { get; set; }
        public string? TEN_DICH_VU { get; set; }
        public string? MA_CHI_SO { get; set; }
        public string? TEN_CHI_SO { get; set; }
        public string? GIA_TRI { get; set; }
        public string? DON_VI_DO { get; set; }
        public string? MO_TA { get; set; }
        public string? KET_LUAN { get; set; }
        public string? NGAY_KQ { get; set; }
        public string? MA_BS_DOC_KQ { get; set; }
        public string? DU_PHONG { get; set; }
        public string? FILE_URL { get; set; }
    }
}