using Domain.QLDH_Entities;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.QLDH_XMLs
{
    public class XML_DVCLSRepository : QLDHGenericRepository<XML_DVCLS>, ITransientDependency
    {
        public XML_DVCLSRepository([NotNull] QLDHContext context) : base(context)
        {
        }
    }
}