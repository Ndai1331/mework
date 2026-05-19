namespace Contract.QLDH_XML.XML_CHECKINs
{
    public class XMLFilterPagingDto : BaseFilterPagingDto
    {
        public string? HO_TEN { set; get; }
        public string? MA_BN { set; get; }
        public string? MA_LK { set; get; }
        public string? PHANLOAISUCKHOE { set; get; }
        public string? BENH_TAT { set; get; }
        public string? XN_NUOC_TIEU { set; get; }
        public string? CDHA_TDCN { set; get; }
        public string? XN_MAU { set; get; }
        public int? CompanyId { set; get; }
        public int? GIOI_TINH { set; get; }
        
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
