using Contract.BloodPressures;
using Contract.BloodPressureServices;
using Domain.BloodPressures;
using System.Linq.Expressions;
using WebClient.RequestHttp;

namespace WebClient.Service.BloodPressures
{
	public class BloodPressureService : IBloodPressureService
    {
        public BloodPressureService()
        {
            
        }

		public async Task<List<BloodPressureDto>> GetListAsync()
        {
            return await RequestClient.GetAPIAsync<List<BloodPressureDto>>("bloodPressures");
        }

		public async Task<List<BloodPressureDto>> GetListByPatientIdAsync(string patientId)
		{
			return await RequestClient.GetAPIAsync<List<BloodPressureDto>>($"bloodPressures/{patientId}");
		}

		public async Task<BloodPressureDto> CreateAsync(CreateUpdateBloodPressureDto input)
        {
            return await RequestClient.PostAPIAsync<BloodPressureDto>("bloodPressures", input);

        }

        public async Task<BloodPressureDto> UpdateAsync(CreateUpdateBloodPressureDto input, Guid id)
        {
            return await RequestClient.PutAPIAsync<BloodPressureDto>($"bloodPressures/{id}" , input);

        }

        public async Task DeleteAsync(Guid id)
        { 
            await RequestClient.DeleteAPIAsync<Task>($"bloodPressures/{id}");
        }

		public Task<List<BloodPressureDto>> GetListAsync(Expression<Func<BloodPressure, bool>>? expression = null)
		{
			throw new NotImplementedException();
		}
	}
}