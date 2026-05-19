using System;

namespace Contract.Statistics
{
    public class StatisticFilter
    {
        public Guid? UserId { get; set; }

        public int FolderTop { get; set; }
        public bool IsGetDownloadRate { get; set; }
        public DateTime? StartDay { get; set; }
        public DateTime? EndDay { get; set; }

    }
}