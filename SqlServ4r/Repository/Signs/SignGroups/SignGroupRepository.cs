using Domain.Signs.SignGroups;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.Signs.SignGroups
{
    public class SignGroupRepository : GenericRepository<SignGroup, int>, ITransientDependency
    {
        public SignGroupRepository([NotNull] DreamContext context) : base(context)
        {
        }
    }
}
