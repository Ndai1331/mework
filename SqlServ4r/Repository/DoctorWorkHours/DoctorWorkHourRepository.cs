using Domain.DoctorWorkHours;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.DoctorWorkHours
{
	public class DoctorWorkHourRepository : GenericRepository<DoctorWorkHour, Guid>, ITransientDependency
	{
		public DoctorWorkHourRepository([NotNull]DreamContext context) : base(context)
		{
		}
	}
}
