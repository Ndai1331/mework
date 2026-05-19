using Contract.MedicalHistories;
using Domain.MedicalHistories;
using System.Linq.Expressions;
using WebClient.RequestHttp;

namespace WebClient.Service.MedicalHistories
{
    public class MedicalHistoryService : IMedicalHistoryService
    {
        public async Task<List<MedicalHistoryDto>> GetListAsync()
        {
            return await RequestClient.GetAPIAsync<List<MedicalHistoryDto>>("medical-histories");
        }

        public async Task<List<MedicalHistoryDto>> GetListByPatientIdAsync(string patientId)
        {
            return await RequestClient.GetAPIAsync<List<MedicalHistoryDto>>($"medical-histories/{patientId}");
        }

        public async Task<MedicalHistoryDto> CreateAsync(CreateUpdateMedicalHistoryDto input)
        {
            return await RequestClient.PostAPIAsync<MedicalHistoryDto>("medical-histories", input);
        }

        public async Task DeleteAsync(Guid id)
        {
            await RequestClient.DeleteAPIAsync<Task>($"medical-histories/{id}");
        }

        public Task<List<MedicalHistoryDto>> GetListAsync(Expression<Func<MedicalHistory, bool>>? expression = null)
        {
            throw new NotImplementedException();
        }

        public async Task<MedicalHistoryDto> UpdateAsync(CreateUpdateMedicalHistoryDto input, Guid id)
        {
            return await RequestClient.PutAPIAsync<MedicalHistoryDto>($"medical-histories/{id}", input);
        }
    }
}
