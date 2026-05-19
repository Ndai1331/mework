using Domain.Signs.SignTemplates;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.Signs.SignTemplates
{
    public class SignTemplateDepartmentRepository : GenericRepository<SignTemplateDepartment, int>, ITransientDependency
    {
        public SignTemplateDepartmentRepository([NotNull] DreamContext context) : base(context)
        {
        }
    }
}
