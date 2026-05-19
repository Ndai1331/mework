using Domain.NotificationTemplates;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.NotificationTemplates
{
    public class NotificationTemplateRepository : GenericRepository<NotificationTemplate, Guid>, ITransientDependency
    {
        public NotificationTemplateRepository([NotNull]DreamContext context) : base(context)
        {
        }
    }
}
