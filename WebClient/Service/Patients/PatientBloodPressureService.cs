using Contract;
using Contract.Patients.PatientBloodPressures;
using WebClient.RequestHttp;

namespace WebClient.Service.Patients
{
    public class PatientBloodPressureService
    {
        public async Task<ApiResponseBase<PatientBloodPressureDto>> CreateAsync(CreateUpdatePatientBloodPressureDto input)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<PatientBloodPressureDto>>("patient-blood-pressures", input);
        }

        public async Task<ApiResponseBase<PatientBloodPressureDto>> DeleteAsync(Guid id)
        {
            return await RequestClient.DeleteAPIAsync<ApiResponseBase<PatientBloodPressureDto>>($"patient-blood-pressures/{id}");
        }

        public async Task<ApiResponseBase<List<PatientBloodPressureDto>>> GetListAsync(Guid patientId)
        {
            return await RequestClient.GetAPIAsync<ApiResponseBase<List<PatientBloodPressureDto>>>($"patient-blood-pressures/{patientId}");
        }

        public async Task<ApiResponseBase<List<PatientBloodPressureDto>>> GetListPagingAsync(BaseFilterPagingDto filterPaging)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<List<PatientBloodPressureDto>>>("patient-blood-pressures", filterPaging);
        }

        public async Task<ApiResponseBase<PatientBloodPressureDto>> UpdateAsync(CreateUpdatePatientBloodPressureDto input, Guid id)
        {
            return await RequestClient.PutAPIAsync<ApiResponseBase<PatientBloodPressureDto>>($"patient-blood-pressures/{id}", input);
        }
    }
}
