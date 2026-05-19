using Domain.Patients;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.Patients.PatientBloodPressures
{
    public class PatientBloodPressureRepository : GenericRepository<PatientBloodPressure, Guid>, ITransientDependency
    {
        public PatientBloodPressureRepository([NotNull] DreamContext context) : base(context)
        {
        }
    }
}
