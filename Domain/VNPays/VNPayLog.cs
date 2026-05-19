using Domain.AppConfigs;
using Domain.Identity.Users;

namespace Domain.VNPays
{
    public class VNPayLog : BaseEntity
    {
        public string? Name { get; set; }
        public string? Message { get; set; }
        public string? VnpTmnCode { get; set; } // Vnp Response
        public string? VnpTxnRef { get; set; }
        public string? VnpTranCode { get; set; }
        public string? VnpTranNo { get; set; }
        public string? VnpAmount { get; set; }
        public string? VnpBankCode { get; set; }
        public Guid? PatientId { get; set; }
        public User? Patient { get; set; }
    }
}
