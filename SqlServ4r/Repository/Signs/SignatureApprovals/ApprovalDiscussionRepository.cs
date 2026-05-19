using Domain.Signs.SignatureApprovals;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.Signs.SignatureApprovals
{
    public class ApprovalDiscussionRepository : GenericRepository<ApprovalDiscussion, Guid>, ITransientDependency
    {
        public ApprovalDiscussionRepository([NotNull] DreamContext context) : base(context)
        {
        }
    }
}
