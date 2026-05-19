using Domain.BMIs;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.BMIs
{
    public class BMIRepository  : GenericRepository<BMI, Guid>, ITransientDependency
    {
        public BMIRepository([NotNull] DreamContext context) : base(context)
        {
        }
    }
}