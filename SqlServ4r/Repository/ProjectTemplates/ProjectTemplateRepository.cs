using Domain.ProjectTemplates;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.ProjectTemplates
{
    public class ProjectTemplateRepository
        : GenericRepository<ProjectTemplate, Guid>,
            ITransientDependency
    {
        public ProjectTemplateRepository([NotNull] DreamContext context)
            : base(context) { }
    }
}
