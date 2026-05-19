using Domain.AppConfigs;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Domain.PushNotifications;

namespace SqlServ4r.Repository.PushNotifications
{
    public class PushNotificationRepository : GenericRepository<PushNotification, Guid>, ITransientDependency
    {
        public PushNotificationRepository([NotNull] DreamContext context) : base(context)
        {
            
        }



        public async Task<List<PushNotification>> GetListNotification(int skip = 0, int take = 5)
        {
            var pushNotifications = await _context.PushNotifications.Where(x=> !x.IsSentNotification)
                .Skip(skip).Take(take)
                .Include(x=> x.Roles)
                .Include(x=> x.Departments)
                .Include(x=> x.Users)
                .ToListAsync();
            return pushNotifications;
        }
    }
}