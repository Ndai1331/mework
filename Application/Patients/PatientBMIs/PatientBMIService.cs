using Contract;
using Contract.Patients.PatientBMIs;
using Core.Const;
using Core.Exceptions;
using Domain.Patients;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.Patients.PatientBMIs;
using System.Linq.Expressions;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.Patients.PatientBMIs
{
    public class PatientBMIService : ServiceBase, IPatientBMIService, ITransientDependency
    {
        private readonly PatientBMIRepository _patientBMIRepository;

        public PatientBMIService(PatientBMIRepository patientBMIRepository)
        {
            _patientBMIRepository = patientBMIRepository;
        }

        public async Task<ApiResponseBase<PatientBMIDto>> DeleteAsync(Guid id)
        {
            ApiResponseBase<PatientBMIDto> result = new ApiResponseBase<PatientBMIDto>();

            try
            {
                var patientBMI = await _patientBMIRepository.FirstOrDefaultAsync(x => x.Id == id);

                if (patientBMI == null)
                    throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);

                patientBMI.IsDeleted = true;
                await _patientBMIRepository.UpdateAsync(patientBMI);

                result.Data = ObjectMapper.Map<PatientBMIDto>(patientBMI);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }

        public async Task<ApiResponseBase<PatientBMIDto>> CreateAsync(CreateUpdatePatientBMIDto input)
        {
            ApiResponseBase<PatientBMIDto> result = new ApiResponseBase<PatientBMIDto>();

            try
            {
                var patientBMI = ObjectMapper.Map<PatientBMI>(input);

                await _patientBMIRepository.AddAsync(patientBMI);

                result.Data = ObjectMapper.Map<PatientBMIDto>(patientBMI);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }

        public async Task<ApiResponseBase<List<PatientBMIDto>>> GetListAsync(Expression<Func<PatientBMI, bool>>? expression = null)
        {
            ApiResponseBase<List<PatientBMIDto>> result = new ApiResponseBase<List<PatientBMIDto>>();

            try
            {
                List<PatientBMI> patientBMIs = new List<PatientBMI>();

                if (expression == null)
                    patientBMIs = await _patientBMIRepository.GetQueryable().Where(x => x.IsDeleted == false).OrderByDescending(x => x.CreatedDate).ToListAsync();
                else
                    patientBMIs = await _patientBMIRepository.GetQueryable().Where(expression).OrderByDescending(x => x.CreatedDate).ToListAsync();

                result.Data = ObjectMapper.Map<List<PatientBMI>, List<PatientBMIDto>>(patientBMIs);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }

        public async Task<ApiResponseBase<PatientBMIDto>> UpdateAsync(CreateUpdatePatientBMIDto input, Guid id)
        {
            ApiResponseBase<PatientBMIDto> result = new ApiResponseBase<PatientBMIDto>();

            try
            {
                var patientBMI = await _patientBMIRepository.FirstOrDefaultAsync(x => x.Id == id);

                if (patientBMI == null)
                    throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);

                var entity = ObjectMapper.Map(input, patientBMI);

                await _patientBMIRepository.UpdateAsync(entity);

                result.Data = ObjectMapper.Map<PatientBMIDto>(entity);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }

        public async Task<ApiResponseBase<List<PatientBMIDto>>> GetListPagingAsync(PatientBMIFilterPagingDto filterPaging)
        {
            ApiResponseBase<List<PatientBMIDto>> result = new ApiResponseBase<List<PatientBMIDto>>();

            try
            {
                List<PatientBMI> patientBMIs =  await _patientBMIRepository.GetQueryable()
                    .Where(x => x.IsDeleted == false && x.PatientId == filterPaging.PatientId)
                    .OrderByDescending(x => x.CreatedDate)
                    .Skip(filterPaging.Skip)
                    .Take(filterPaging.Take)
                    .ToListAsync();

                result.Data = ObjectMapper.Map<List<PatientBMI>, List<PatientBMIDto>>(patientBMIs);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }
    }
}
