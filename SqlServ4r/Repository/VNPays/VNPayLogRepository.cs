using Domain.VNPays;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.VNPays
{
    public class VNPayLogRepository : GenericRepository<VNPayLog, Guid>, ITransientDependency
    {
        public VNPayLogRepository([NotNull] DreamContext context) : base(context)
        {
        }
    }
}
