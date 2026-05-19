using Contract.GlycemicIndexs;
using Contract.GlycemicIndexServices;
using Domain.GlycemicIndexs;
using System.Linq.Expressions;
using WebClient.RequestHttp;

namespace WebClient.Service.GlycemicIndexs
{
	public class GlycemicIndexService : IGlycemicIndexService
    {
        public GlycemicIndexService()
        {
            
        }

		public async Task<List<GlycemicIndexDto>> GetListAsync()
        {
            return await RequestClient.GetAPIAsync<List<GlycemicIndexDto>>("glycemicIndexs");
        }

		public async Task<List<GlycemicIndexDto>> GetListByPatientIdAsync(string patientId)
		{
			return await RequestClient.GetAPIAsync<List<GlycemicIndexDto>>($"glycemicIndexs/{patientId}");
		}

		public async Task<GlycemicIndexDto> CreateAsync(CreateUpdateGlycemicIndexDto input)
        {
            return await RequestClient.PostAPIAsync<GlycemicIndexDto>("glycemicIndexs", input);
        }

        public async Task<GlycemicIndexDto> UpdateAsync(CreateUpdateGlycemicIndexDto input, Guid id)
        {
            return await RequestClient.PutAPIAsync<GlycemicIndexDto>($"glycemicIndexs/{id}" , input);
        }

        public async Task DeleteAsync(Guid id)
        { 
            await RequestClient.DeleteAPIAsync<Task>($"glycemicIndexs/{id}");
        }

		public Task<List<GlycemicIndexDto>> GetListAsync(Expression<Func<GlycemicIndex, bool>>? expression = null)
		{
			throw new NotImplementedException();
		}
	}
}