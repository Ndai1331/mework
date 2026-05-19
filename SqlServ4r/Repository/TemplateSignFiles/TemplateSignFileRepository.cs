using Domain.TemplateSignFiles;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.TemplateSignFiles
{
    public class TemplateSignFileRepository : GenericRepository<TemplateSignFile, Guid>, ITransientDependency
    {
        public TemplateSignFileRepository([NotNull] DreamContext context)
            : base(context) { }

    }
}
