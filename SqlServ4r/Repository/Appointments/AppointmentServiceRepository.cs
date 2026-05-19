using Domain.Appointments;
using Domain.AppointmentServices;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.Appointments
{
    public class AppointmentServiceRepository : GenericRepository<AppointmentService, Guid>, ITransientDependency
    {
        public AppointmentServiceRepository([NotNull] DreamContext context) : base(context)
        {
        }
    }
}