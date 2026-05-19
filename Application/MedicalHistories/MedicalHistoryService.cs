using Contract.MedicalHistories;
using Core.Const;
using Core.Exceptions;
using Domain.MedicalHistories;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.MedicalHistories;
using System.Linq.Expressions;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.MedicalHistories
{
    public class MedicalHistoryService : ServiceBase, IMedicalHistoryService, ITransientDependency
    {
        private readonly MedicalHistoryRepository _medicalHistoryRepository;

        public MedicalHistoryService(MedicalHistoryRepository medicalHistoryRepository)
        {
            _medicalHistoryRepository = medicalHistoryRepository;
        }

        public async Task<MedicalHistoryDto> CreateAsync(CreateUpdateMedicalHistoryDto input)
        {
            var medicalHistory = ObjectMapper.Map<MedicalHistory>(input);

            await _medicalHistoryRepository.AddAsync(medicalHistory);

            return ObjectMapper.Map<MedicalHistoryDto>(medicalHistory);
        }

        public async Task DeleteAsync(Guid id)
        {
            var medicalHistory = await _medicalHistoryRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (medicalHistory == null)
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);

            _medicalHistoryRepository.Remove(medicalHistory);
        }

        public async Task<List<MedicalHistoryDto>> GetListAsync(Expression<Func<MedicalHistory, bool>>? expression = null)
        {
            List<MedicalHistory> medicalHistories = new List<MedicalHistory>();
            if (expression == null)
                medicalHistories = await _medicalHistoryRepository.GetQueryable().ToListAsync();
            else
                medicalHistories = await _medicalHistoryRepository.GetQueryable().Where(expression).ToListAsync();

            return ObjectMapper.Map<List<MedicalHistory>, List<MedicalHistoryDto>>(medicalHistories);
        }

        public async Task<MedicalHistoryDto> UpdateAsync(CreateUpdateMedicalHistoryDto input, Guid id)
        {
            var medicalHistory = await _medicalHistoryRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (medicalHistory == null)
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);

            var entity = ObjectMapper.Map(input, medicalHistory);

            await _medicalHistoryRepository.UpdateAsync(entity);

            return ObjectMapper.Map<MedicalHistoryDto>(entity);
        }
    }
}
