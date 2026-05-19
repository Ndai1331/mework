using Contract.Specialties;
using Core.Const;
using Core.Exceptions;
using Domain.Specialties;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.Specialties;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.Specialties
{
    public class SpecialtyService : ServiceBase, ISpecialtyService, ITransientDependency
    {
        private readonly SpecialtyRepository _specialtyRepository;

        public SpecialtyService(SpecialtyRepository specialtyRepository)
        {
            _specialtyRepository = specialtyRepository;
        }

        public async Task<SpecialtyDto> CreateAsync(CreateUpdateSpecialtyDto input)
        {
            (input.Name, input.Code) = TrimText(input.Name, input.Code);
            var specialty = ObjectMapper.Map<Specialty>(input);
            await _specialtyRepository.InsertAsync(specialty);

            return ObjectMapper.Map<Specialty, SpecialtyDto>(specialty);
        }

        public async Task DeleteAsync(Guid id)
        {
            var specialty = await _specialtyRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (specialty is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            specialty.IsDeleted = true;
            await _specialtyRepository.UpdateAsync(specialty);
        }

        public async Task<List<SpecialtyDto>> GetListAsync()
        {
            var specialties = await _specialtyRepository.GetQueryable().Include(x => x.ImageFile).Where(x => x.IsDeleted == false).OrderBy(x => x.ODX).ToListAsync();

            return ObjectMapper.Map<List<Specialty>, List<SpecialtyDto>>(specialties);
        }

        public async Task<SpecialtyDto> UpdateAsync(CreateUpdateSpecialtyDto input, Guid id)
        {
            (input.Name, input.Code) = TrimText(input.Name, input.Code);

            var specialty = await _specialtyRepository.FirstOrDefaultAsync(x => x.Id == id);
            if (specialty is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            var entity = ObjectMapper.Map(input, specialty);
            await _specialtyRepository.UpdateAsync(entity);

            return ObjectMapper.Map<Specialty, SpecialtyDto>(entity);
        }

        private (string? Name, string? Code) TrimText(string? name, string? code)
        {
            return (name?.Trim(), code?.Trim().ToUpper());
        }
    }
}
