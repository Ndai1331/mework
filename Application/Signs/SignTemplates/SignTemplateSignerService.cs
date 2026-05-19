using Contract.Signs.SignTemplates;
using Domain.Signs.SignTemplates;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.Signs.SignTemplates;
using Volo.Abp.DependencyInjection;

namespace Application.Signs.SignTemplates
{
    public class SignTemplateSignerService : ServiceBase, ISignTemplateSignerService, ITransientDependency
    {
        private readonly SignTemplateSignerRepository _signTemplateSignerRepository;

        public SignTemplateSignerService(SignTemplateSignerRepository signTemplateSignerRepository)
        {
            _signTemplateSignerRepository = signTemplateSignerRepository ?? throw new ArgumentNullException(nameof(signTemplateSignerRepository));
        }

        public async Task<List<SignTemplateSignerDto>> GetBySignTemplateIdAsync(int signTemplateId)
        {
            var entities = await _signTemplateSignerRepository
                .GetQueryable()
                .AsNoTracking()
                .Include(c => c.SignTemplate)
                .Include(c => c.User)
                .Where(x => x.SignTemplateId == signTemplateId)
                .OrderBy(x => x.Id)
                .ToListAsync();

            return ObjectMapper.Map<List<SignTemplateSigner>, List<SignTemplateSignerDto>>(entities);
        }
    }
}
