using Domain.TaskTemplates;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.TaskTemplates
{
    public class TaskTemplateRepository
        : GenericRepository<TaskTemplate, Guid>,
            ITransientDependency
    {
        public TaskTemplateRepository([NotNull] DreamContext context)
            : base(context) { }
    }
}
