using Domain.DoctorServices;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using JetBrains.Annotations;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.DoctorServices
{
	public class DoctorServiceRepository : GenericRepository<DoctorService, Guid>, ITransientDependency
	{
		public DoctorServiceRepository([NotNull] DreamContext context) : base(context)
		{
		}
	}
}
