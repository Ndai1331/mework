using Core.Enum;
using System.ComponentModel.DataAnnotations;

namespace Domain.QLDH_Entities
{
    public class XML_DBCLS
    {
        public XML_DBCLS()
        {
            STT = 0;
        }

        [MaxLength(100)]
        public string MA_LK { get; set; }
        public int? STT { get; set; }
        public string? DIEN_BIEN_LS { get; set; }
        public string? GIAI_DOAN_BENH { get; set; }
        public string? HOI_CHAN { get; set; }
        public string? PHAU_THUAT { get; set; }
        public string? THOI_DIEM_DBLS { get; set; }
        public string? NGUOI_THUC_HIEN { get; set; }
        public string? DU_PHONG { get; set; }
        public string? FILE_URL { get; set; }
    }
}