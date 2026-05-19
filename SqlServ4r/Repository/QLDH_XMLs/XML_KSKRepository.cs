using Domain.QLDH_Entities;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.QLDH_XMLs
{
    public class XML_KSKRepository : QLDHGenericRepository<XML_KSK>, ITransientDependency
    {
        public XML_KSKRepository([NotNull] QLDHContext context) : base(context)
        {
        }
    }
}