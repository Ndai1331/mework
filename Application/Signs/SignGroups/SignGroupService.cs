using Contract.Signs.SignGroups;
using Core.Const;
using Core.Exceptions;
using Domain.Signs.SignGroups;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.Signs.SignGroups;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.Signs.SignGroups
{
    public class SignGroupService : ServiceBase, ISignGroupService, ITransientDependency
    {
        private readonly SignGroupRepository _repository;

        public SignGroupService(SignGroupRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }
        public async Task<SignGroupDto> CreateAsync(CreateUpdateSignGroupDto input)
        {
            (input.Name, input.Code) = TrimText(input.Name, input.Code);
            var entity = ObjectMapper.Map<SignGroup>(input);
            await _repository.InsertAsync(entity);

            return ObjectMapper.Map<SignGroup, SignGroupDto>(entity);
        }

        public async Task DeleteAsync(int id)
        {
            var specialty = await _repository.FirstOrDefaultAsync(x => x.Id == id);

            if (specialty is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            specialty.IsDeleted = true;
            await _repository.UpdateAsync(specialty);
        }

        public async Task<List<SignGroupDto>> GetAllAsync()
        {
            var entities = await _repository
                .GetQueryable()
                .AsNoTracking()
                .Where(x => !x.IsDeleted)
                .OrderBy(x => x.Id)
                .ToListAsync();

            return ObjectMapper.Map<List<SignGroup>, List<SignGroupDto>>(entities);
        }

        public async Task<SignGroupDto> UpdateAsync(CreateUpdateSignGroupDto input, int id)
        {
            (input.Name, input.Code) = TrimText(input.Name, input.Code);

            var oldEntity = await _repository.FirstOrDefaultAsync(x => x.Id == id);
            if (oldEntity is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            var entity = ObjectMapper.Map(input, oldEntity);
            entity.CreatedDate = oldEntity.CreatedDate;
            entity.CreatedBy = oldEntity.CreatedBy;
            entity.ModifiedDate = DateTime.Now;

            await _repository.UpdateAsync(entity);

            return ObjectMapper.Map<SignGroup, SignGroupDto>(entity);
        }

        private static (string Name, string Code) TrimText(string name, string code)
        {
            return (name.Trim(), code.Trim().ToUpper());
        }

        public async Task<SignGroupDto> GetByIdAsync(int id)
        {
            var entity = await _repository.FirstOrDefaultAsync(x => x.Id == id);
            if (entity is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            return ObjectMapper.Map<SignGroup, SignGroupDto>(entity);
        }
    }
}
