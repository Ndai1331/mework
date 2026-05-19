using Contract;
using Contract.Patients.PatientBMIs;
using Domain.Patients;
using System.Linq.Expressions;
using WebClient.RequestHttp;

namespace WebClient.Service.Patients
{
    public class PatientBMIService
    {
        public async Task<ApiResponseBase<PatientBMIDto>> CreateAsync(CreateUpdatePatientBMIDto input)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<PatientBMIDto>>($"patient-bmis", input);
        }

        public async Task<ApiResponseBase<PatientBMIDto>> DeleteAsync(Guid id)
        {
            return await RequestClient.DeleteAPIAsync<ApiResponseBase<PatientBMIDto>>($"patient-bmis/{id}");
        }

        public async Task<ApiResponseBase<List<PatientBMIDto>>> GetListAsync(Guid patientId)
        {
            return await RequestClient.GetAPIAsync<ApiResponseBase<List<PatientBMIDto>>>($"patient-bmis/{patientId}");
        }

        public async Task<ApiResponseBase<List<PatientBMIDto>>> GetListPagingAsync(BaseFilterPagingDto filterPaging)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<List<PatientBMIDto>>>("patient-bmis/filters", filterPaging);
        }

        public async Task<ApiResponseBase<PatientBMIDto>> UpdateAsync(CreateUpdatePatientBMIDto input, Guid id)
        {
            return await RequestClient.PutAPIAsync<ApiResponseBase<PatientBMIDto>>($"patient-bmis/{id}", input);
        }
    }
}
