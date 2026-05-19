using Contract.Base;
using Core.Enum;

namespace Contract.Identity.UserManager
{
    public class PhoneBookFilter : FilterBase
    {
        public RoleClaimEnum? Role { set; get; }
    }
}