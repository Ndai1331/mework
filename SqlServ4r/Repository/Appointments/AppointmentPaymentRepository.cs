using Domain.AppointmentPayments;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.Appointments
{
    public class AppointmentPaymentRepository : GenericRepository<AppointmentPayment, Guid>, ITransientDependency
    {
        public AppointmentPaymentRepository([NotNull] DreamContext context) : base(context)
        {
        }
    }
}