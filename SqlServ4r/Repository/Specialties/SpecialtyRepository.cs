using Domain.Specialties;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using JetBrains.Annotations;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.Specialties
{
	public class SpecialtyRepository : GenericRepository<Specialty, Guid>, ITransientDependency
	{
        public SpecialtyRepository([NotNull] DreamContext context) : base(context)
        {
        }
	}
}
