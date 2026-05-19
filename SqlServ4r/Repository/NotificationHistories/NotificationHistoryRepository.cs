using Domain.NotificationsHistories;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.NotificationHistories
{
    public class NotificationHistoryRepository : GenericRepository<NotificationHistory, Guid>, ITransientDependency
    {
        public NotificationHistoryRepository([NotNull]DreamContext context) : base(context)
        {
        }
    }
}
