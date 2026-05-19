using Core.Enum;
using System.Text.Json.Serialization;

namespace Contract.Signs.SignatureApprovals
{
    public class SignApprovalRequest
    {
        public List<Guid> Ids { get; set; } = new List<Guid>(); 
        public Guid SignerId { get; set; }
        public Guid RefSignerId { get; set; }
        public string Note { get; set; } = string.Empty;
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public ApproverAction Action { get; set; }
    }
}
