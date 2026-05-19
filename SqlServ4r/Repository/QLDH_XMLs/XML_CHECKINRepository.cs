using Domain.QLDH_Entities;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.QLDH_XMLs
{
    public class XML_CHECKINRepository : QLDHGenericRepository<XML_CHECKIN>, ITransientDependency
    {
        public XML_CHECKINRepository([NotNull] QLDHContext context) : base(context)
        {
        }
    }
}