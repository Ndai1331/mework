using System.ComponentModel;

namespace Core.Enum
{
    public enum ApproverAction
    {
        [Description("Chờ ký")]
        None = 0,
        [Description("Đồng ý")]
        Approve,
        [Description("Từ chối")]
        Reject,
        [Description("Chuyển tiếp")]
        Forward,
        [Description("Ủy quyền")]
        Authority,
        [Description("Trả lại")]
        Returned,
        [Description("Hủy ký")]
        Cancel
    }
}
