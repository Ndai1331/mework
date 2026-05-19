using Domain.Patients;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.Patients.PatientGlycemicIndexs
{
    public class PatientGlycemicIndexRepository : GenericRepository<PatientGlycemicIndex, Guid>, ITransientDependency
    {
        public PatientGlycemicIndexRepository([NotNull]DreamContext context) : base(context)
        {
        }
    }
}
