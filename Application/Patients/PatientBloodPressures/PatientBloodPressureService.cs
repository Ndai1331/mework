using Contract;
using Contract.Patients.PatientBloodPressures;
using Core.Const;
using Core.Exceptions;
using Domain.Patients;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.Patients.PatientBloodPressures;
using System.Linq.Expressions;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.Patients.PatientBloodPressures
{
    public class PatientBloodPressureService : ServiceBase, IPatientloodPressureService, ITransientDependency
    {
        private readonly PatientBloodPressureRepository _patientBloodPressureRepository;

        public PatientBloodPressureService(PatientBloodPressureRepository patientBloodPressureRepository)
        {
            _patientBloodPressureRepository = patientBloodPressureRepository;
        }

        public async Task<ApiResponseBase<PatientBloodPressureDto>> CreateAsync(CreateUpdatePatientBloodPressureDto input)
        {
            ApiResponseBase<PatientBloodPressureDto> result = new ApiResponseBase<PatientBloodPressureDto>();
            try
            {
                var patientBloodPressure = ObjectMapper.Map<PatientBloodPressure>(input);

                await _patientBloodPressureRepository.AddAsync(patientBloodPressure);

                result.Data = ObjectMapper.Map<PatientBloodPressureDto>(patientBloodPressure);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;

        }

        public async Task<ApiResponseBase<PatientBloodPressureDto>> DeleteAsync(Guid id)
        {
            ApiResponseBase<PatientBloodPressureDto> result = new ApiResponseBase<PatientBloodPressureDto>();
            try
            {
                var patientBloodPressure = await _patientBloodPressureRepository.FirstOrDefaultAsync(x => x.Id == id);

                if (patientBloodPressure == null)
                    throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.NotFound);

                patientBloodPressure.IsDeleted = true;

                await _patientBloodPressureRepository.UpdateAsync(patientBloodPressure);

                result.Data = ObjectMapper.Map<PatientBloodPressureDto>(patientBloodPressure);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }

        public async Task<ApiResponseBase<List<PatientBloodPressureDto>>> GetListAsync(Expression<Func<PatientBloodPressure, bool>>? expression = null)
        {
            ApiResponseBase<List<PatientBloodPressureDto>> result = new ApiResponseBase<List<PatientBloodPressureDto>>();
            try
            {
                List<PatientBloodPressure> patientBloodPressures = new List<PatientBloodPressure>();

                if (expression == null)
                    patientBloodPressures = await _patientBloodPressureRepository.GetQueryable().Where(x => x.IsDeleted == false).OrderByDescending(x => x.CreatedDate).ToListAsync();
                else
                    patientBloodPressures = await _patientBloodPressureRepository.GetQueryable().Where(expression).OrderByDescending(x => x.CreatedDate).ToListAsync();

                result.Data = ObjectMapper.Map<List<PatientBloodPressure>, List<PatientBloodPressureDto>>(patientBloodPressures);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }

        public async Task<ApiResponseBase<List<PatientBloodPressureDto>>> GetListPagingAsync(PatientBloodPressureFilterPagingDto filterPaging)
        {
            ApiResponseBase<List<PatientBloodPressureDto>> result = new ApiResponseBase<List<PatientBloodPressureDto>>();
            try
            {
                List<PatientBloodPressure> patientBloodPressures = await _patientBloodPressureRepository.GetQueryable()
                    .Where(x => x.IsDeleted == false && x.PatientId == filterPaging.PatientId)
                    .OrderByDescending(x => x.CreatedDate)
                    .Skip(filterPaging.Skip)
                    .Take(filterPaging.Take)
                    .ToListAsync();

                result.Data = ObjectMapper.Map<List<PatientBloodPressure>, List<PatientBloodPressureDto>>(patientBloodPressures);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }

        public async Task<ApiResponseBase<PatientBloodPressureDto>> UpdateAsync(CreateUpdatePatientBloodPressureDto input, Guid id)
        {
            ApiResponseBase<PatientBloodPressureDto> result = new ApiResponseBase<PatientBloodPressureDto>();
            try
            {
                var patientBloodPressure = await _patientBloodPressureRepository.FirstOrDefaultAsync(x => x.Id == id);

                if (patientBloodPressure == null)
                    throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.NotFound);

                var entity = ObjectMapper.Map(input, patientBloodPressure);

                await _patientBloodPressureRepository.UpdateAsync(entity);

                result.Data = ObjectMapper.Map<PatientBloodPressureDto>(entity);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }
    }
}
