using Domain.GlycemicIndexs;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.GlycemicIndexs
{
    public class GlycemicIndexRepository  : GenericRepository<GlycemicIndex, Guid>, ITransientDependency
    {
        public GlycemicIndexRepository([NotNull] DreamContext context) : base(context)
        {
        }
    }
}