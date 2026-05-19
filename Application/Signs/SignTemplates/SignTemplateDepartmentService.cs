using Contract.Signs.SignTemplates;
using Domain.Signs.SignTemplates;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.Signs.SignTemplates;
using Volo.Abp.DependencyInjection;

namespace Application.Signs.SignTemplates
{
    public class SignTemplateDepartmentService : ServiceBase, ISignTemplateDepartmentService, ITransientDependency
    {
        private readonly SignTemplateDepartmentRepository _signTemplateDepartmentRepository;

        public SignTemplateDepartmentService(SignTemplateDepartmentRepository signTemplateDepartmentRepository)
        {
            _signTemplateDepartmentRepository = signTemplateDepartmentRepository ?? throw new ArgumentNullException(nameof(signTemplateDepartmentRepository));
        }

        public async Task<List<SignTemplateDepartmentDto>> GetBySignTemplateIdAsync(int signTemplateId)
        {
            var entities = await _signTemplateDepartmentRepository
                .GetQueryable()
                .AsNoTracking()
                .Include(c => c.SignTemplate)
                .Include(c => c.Department)
                .Where(x => x.SignTemplateId == signTemplateId)
                .OrderBy(x => x.Id)
                .ToListAsync();

            return ObjectMapper.Map<List<SignTemplateDepartment>, List<SignTemplateDepartmentDto>>(entities);
        }
    }
}
