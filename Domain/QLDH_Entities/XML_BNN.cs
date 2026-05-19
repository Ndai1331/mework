using Core.Enum;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace Domain.QLDH_Entities
{
    public class XML_BNN
    {
        public XML_BNN()
        {
            STT = 0;
        }
            
        [Required]
        [NotNull]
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
        public string? MONG { get; set; }
        public string? NIEM_MAC { get; set; }
        public string? HE_TAO_MAU { get; set; }
        public string? VAN_DONG { get; set; }
        public string? TIM_MACH { get; set; }
        public string? HACH_BH { get; set; }
        public string? MAO_MACH { get; set; }
        public string? PHAN_LOAI_SK { get; set; }
        public string? BENH_TAT { get; set; }
        public string? HUONG_GIAI_QUYET { get; set; }
        public string? KET_LUAN_CHUNG { get; set; }
        public string? FILE_URL { get; set; }
    }
}