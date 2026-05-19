using Domain.DoctorSpecialties;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using JetBrains.Annotations;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.DoctorSpecialties
{
    public class DoctorSpecialtyRepository : GenericRepository<DoctorSpecialty, Guid>, ITransientDependency
    {
        public DoctorSpecialtyRepository([NotNull] DreamContext context) : base(context)
        {
        }
    }
}
