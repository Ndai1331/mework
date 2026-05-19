using Contract;
using Contract.Patients.PatientGlycemicIndexs;
using Core.Const;
using Core.Exceptions;
using Domain.Patients;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.Patients.PatientGlycemicIndexs;
using System.Linq.Expressions;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.Patients.PatientGlycemicIndexs
{
    public class PatientGlycemicIndexService : ServiceBase, IPatientGlycemicIndexService, ITransientDependency
    {
        private readonly PatientGlycemicIndexRepository _patientGlycemicIndexRepository;

        public PatientGlycemicIndexService(PatientGlycemicIndexRepository patientGlycemicIndexRepository)
        {
            _patientGlycemicIndexRepository = patientGlycemicIndexRepository;
        }

        public async Task<ApiResponseBase<PatientGlycemicIndexDto>> CreateAsync(CreateUpdatePatientGlycemicIndexDto input)
        {
            ApiResponseBase<PatientGlycemicIndexDto> result = new ApiResponseBase<PatientGlycemicIndexDto>();

            try
            {
                var patinetGlycemicIndex = ObjectMapper.Map<PatientGlycemicIndex>(input);

                await _patientGlycemicIndexRepository.AddAsync(patinetGlycemicIndex);

                result.Data = ObjectMapper.Map<PatientGlycemicIndexDto>(patinetGlycemicIndex);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }

        public async Task<ApiResponseBase<PatientGlycemicIndexDto>> DeleteAsync(Guid id)
        {
            ApiResponseBase<PatientGlycemicIndexDto> result = new ApiResponseBase<PatientGlycemicIndexDto>();

            try
            {
                var patinetGlycemicIndex = await _patientGlycemicIndexRepository.FirstOrDefaultAsync(x => x.Id == id);

                if (patinetGlycemicIndex == null)
                    throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.NotFound);

                patinetGlycemicIndex.IsDeleted = true;

                await _patientGlycemicIndexRepository.UpdateAsync(patinetGlycemicIndex);

                result.Data = ObjectMapper.Map<PatientGlycemicIndexDto>(patinetGlycemicIndex);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }

        public async Task<ApiResponseBase<List<PatientGlycemicIndexDto>>> GetListAsync(Expression<Func<PatientGlycemicIndex, bool>>? expression = null)
        {
            ApiResponseBase<List<PatientGlycemicIndexDto>> result = new ApiResponseBase<List<PatientGlycemicIndexDto>>();

            try
            {
                List<PatientGlycemicIndex> patientGlycemicIndexs = new List<PatientGlycemicIndex>();

                if (expression == null)
                    patientGlycemicIndexs = await _patientGlycemicIndexRepository.GetQueryable().Where(x => x.IsDeleted == false).OrderByDescending(x => x.CreatedDate).ToListAsync();
                else
                    patientGlycemicIndexs = await _patientGlycemicIndexRepository.GetQueryable().Where(expression).OrderByDescending(x => x.CreatedDate).ToListAsync();

                result.Data = ObjectMapper.Map<List<PatientGlycemicIndex>, List<PatientGlycemicIndexDto>>(patientGlycemicIndexs);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }

        public async Task<ApiResponseBase<List<PatientGlycemicIndexDto>>> GetListPagingAsync(PatientGlycemicIndexFilterPagingDto filterPaging)
        {
            ApiResponseBase<List<PatientGlycemicIndexDto>> result = new ApiResponseBase<List<PatientGlycemicIndexDto>>();

            try
            {
                List<PatientGlycemicIndex> patientGlycemicIndexs = await _patientGlycemicIndexRepository.GetQueryable()
                    .Where(x => x.IsDeleted == false && x.PatientId == filterPaging.PatientId)
                    .OrderByDescending(x => x.CreatedDate)
                    .Skip(filterPaging.Skip)
                    .Take(filterPaging.Take)
                    .ToListAsync();
                
                result.Data = ObjectMapper.Map<List<PatientGlycemicIndex>, List<PatientGlycemicIndexDto>>(patientGlycemicIndexs);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }

        public async Task<ApiResponseBase<PatientGlycemicIndexDto>> UpdateAsync(CreateUpdatePatientGlycemicIndexDto input, Guid id)
        {
            ApiResponseBase<PatientGlycemicIndexDto> result = new ApiResponseBase<PatientGlycemicIndexDto>();

            try
            {
                var patinetGlycemicIndex = await _patientGlycemicIndexRepository.FirstOrDefaultAsync(x => x.Id == id);

                if (patinetGlycemicIndex == null)
                    throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.NotFound);

                var entity = ObjectMapper.Map(input, patinetGlycemicIndex);

                await _patientGlycemicIndexRepository.UpdateAsync(entity);

                result.Data = ObjectMapper.Map<PatientGlycemicIndexDto>(entity);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }
    }
}
