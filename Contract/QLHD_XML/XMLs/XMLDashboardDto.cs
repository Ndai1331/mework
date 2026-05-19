using Contract.UnitStatistics;

namespace Contract.QLDH_XML.XMLs
{
    public class XMLDashboardDto
    {
        public DataItem[] ICD10Chart { set; get; } = new DataItem[0];
        public DataItem[] GenderChart { set; get; } = new DataItem[0];
        public DataItem[] TypeHealthChart { set; get; } = new DataItem[0];
    }
}

