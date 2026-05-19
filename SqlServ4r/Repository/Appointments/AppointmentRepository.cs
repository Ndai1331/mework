using Domain.Appointments;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.Appointments
{
    public class AppointmentRepository  : GenericRepository<Appointment, Guid>, ITransientDependency
    {
        public AppointmentRepository([NotNull] DreamContext context) : base(context)
        {
        }
    }
}