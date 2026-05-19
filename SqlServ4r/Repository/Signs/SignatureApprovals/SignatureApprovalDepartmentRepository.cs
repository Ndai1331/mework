using Domain.Signs.SignatureApprovals;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.Signs.SignatureApprovals
{
    public class SignatureApprovalDepartmentRepository : GenericRepository<SignatureApprovalDepartment, Guid>, ITransientDependency
    {
        public SignatureApprovalDepartmentRepository([NotNull] DreamContext context) : base(context)
        {
        }
    }
}
