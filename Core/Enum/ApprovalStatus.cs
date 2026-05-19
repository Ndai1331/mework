using System.ComponentModel;

namespace Core.Enum
{
    public enum ApprovalStatus
    {
        [Description("Lưu nháp")]
        Draft = 1,
        [Description("Đang chờ ký")]
        Pending,
        [Description("Đã duyệt")]
        Approved,
        [Description("Từ chối")]
        Rejected,
        [Description("Trả lại")]
        Returned,
    }
}
