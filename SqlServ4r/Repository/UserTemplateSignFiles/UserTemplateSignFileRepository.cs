using Domain.TemplateSignFiles;
using Domain.UserTemplateSignFiles;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.UserTemplateSignFiles
{
    public class UserTemplateSignFileRepository : GenericRepository<UserTemplateSignFile, Guid>, ITransientDependency
    {
        public UserTemplateSignFileRepository([NotNull] DreamContext context)
            : base(context) { }

    }
}
