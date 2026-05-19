using Contract.BMIs;
using Contract.BMIServices;
using Domain.BMIs;
using System.Linq.Expressions;
using WebClient.RequestHttp;

namespace WebClient.Service.BMIs
{
	public class BMIService : IBMIService
    {
        public BMIService()
        {
            
        }

		public async Task<List<BMIDto>> GetListAsync()
        {
            return await RequestClient.GetAPIAsync<List<BMIDto>>("bmis");
        }

		public async Task<List<BMIDto>> GetListByPatientIdAsync(string patientId)
		{
			return await RequestClient.GetAPIAsync<List<BMIDto>>($"bmis/{patientId}");
		}

		public async Task<BMIDto> CreateAsync(CreateUpdateBMIDto input)
        {
            return await RequestClient.PostAPIAsync<BMIDto>("bmis", input);

        }

        public async Task<BMIDto> UpdateAsync(CreateUpdateBMIDto input, Guid id)
        {
            return await RequestClient.PutAPIAsync<BMIDto>($"bmis/{id}" , input);

        }

        public async Task DeleteAsync(Guid id)
        { 
            await RequestClient.DeleteAPIAsync<Task>($"bmis/{id}");
        }

		public Task<List<BMIDto>> GetListAsync(Expression<Func<BMI, bool>>? expression = null)
		{
			throw new NotImplementedException();
		}
	}
}