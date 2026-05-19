using Contract;
using Contract.Patients.PatientGlycemicIndexs;
using WebClient.RequestHttp;

namespace WebClient.Service.Patients
{
    public class PatientGlycemicIndexService
    {
        public async Task<ApiResponseBase<PatientGlycemicIndexDto>> CreateAsync(CreateUpdatePatientGlycemicIndexDto input)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<PatientGlycemicIndexDto>>("patient-glycemic-indexs", input);
        }

        public async Task<ApiResponseBase<PatientGlycemicIndexDto>> DeleteAsync(Guid id)
        {
            return await RequestClient.DeleteAPIAsync<ApiResponseBase<PatientGlycemicIndexDto>>($"patient-glycemic-indexs/{id}");
        }

        public async Task<ApiResponseBase<List<PatientGlycemicIndexDto>>> GetListAsync(Guid patientId)
        {
            return await RequestClient.GetAPIAsync<ApiResponseBase<List<PatientGlycemicIndexDto>>>($"patient-glycemic-indexs/{patientId}");
        }

        public async Task<ApiResponseBase<List<PatientGlycemicIndexDto>>> GetListPagingAsync(BaseFilterPagingDto filterPaging)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<List<PatientGlycemicIndexDto>>>("patient-glycemic-indexs", filterPaging);
        }

        public async Task<ApiResponseBase<PatientGlycemicIndexDto>> UpdateAsync(CreateUpdatePatientGlycemicIndexDto input, Guid id)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<PatientGlycemicIndexDto>>($"patient-glycemic-indexs/{id}", input);
        }
    }
}
