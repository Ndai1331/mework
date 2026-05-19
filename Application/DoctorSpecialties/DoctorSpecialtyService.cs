using Contract.DoctorSpecialties;
using Core.Const;
using Core.Exceptions;
using Domain.DoctorSpecialties;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.DoctorSpecialties;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.DoctorSpecialties
{
    public class DoctorSpecialtyService : ServiceBase, IDoctorSpecialtyService, ITransientDependency
    {
        private readonly DoctorSpecialtyRepository _doctorSpecialtyRepository;

        public DoctorSpecialtyService(DoctorSpecialtyRepository doctorSpecialtyRepository)
        {
            _doctorSpecialtyRepository = doctorSpecialtyRepository;
        }
        public async Task<List<DoctorSpecialtyDto>> GetListAsync()
        {
            var doctorSpecialties = await _doctorSpecialtyRepository.GetQueryable().Include(x => x.Doctor).Include(x => x.Specialty).ToListAsync();
            return ObjectMapper.Map<List<DoctorSpecialty>, List<DoctorSpecialtyDto>>(doctorSpecialties);
        }

        public async Task<DoctorSpecialtyDto> UpdateAsync(CreateUpdateDoctorSpecialtyDto input, Guid id)
        {
            var doctorSpecialty = await _doctorSpecialtyRepository.FirstOrDefaultAsync(s => s.Id == id);

            if (doctorSpecialty == null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            var entity = ObjectMapper.Map(input, doctorSpecialty);
            await _doctorSpecialtyRepository.UpdateAsync(entity);

            return ObjectMapper.Map<DoctorSpecialty, DoctorSpecialtyDto>(entity);
        }
    }
}
