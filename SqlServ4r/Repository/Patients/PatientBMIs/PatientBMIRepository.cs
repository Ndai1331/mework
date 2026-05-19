using Domain.Patients;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.Patients.PatientBMIs
{
    public class PatientBMIRepository : GenericRepository<PatientBMI, Guid>, ITransientDependency
    {
        public PatientBMIRepository([NotNull]DreamContext context) : base(context)
        {
        }
    }
}
