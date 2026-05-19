using Domain.MedicalHistories;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.MedicalHistories
{
    public class MedicalHistoryRepository : GenericRepository<MedicalHistory, Guid>, ITransientDependency
    {
        public MedicalHistoryRepository([NotNull] DreamContext context) : base(context) { }
    }
}
