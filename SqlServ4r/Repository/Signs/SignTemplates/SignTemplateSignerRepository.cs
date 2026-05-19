using Domain.Signs.SignTemplates;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.Signs.SignTemplates
{
    public class SignTemplateSignerRepository : GenericRepository<SignTemplateSigner, int>, ITransientDependency
    {
        public SignTemplateSignerRepository([NotNull] DreamContext context) : base(context)
        {
        }
    }
}
