using Contract.Provinces;
using Contract.Wards;
using WebClient.RequestHttp;

namespace WebClient.Service.Wards
{
    public class WardService : IWardService
    {
        public WardService()
        {

        }
        public async Task<WardDto> GetByIdAsync(Guid id)
        {
            return await RequestClient.GetAPIAsync<WardDto>($"wards/get-by-id/{id}");
        }
        public async Task<List<WardDto>> GetListAsync()
        {
            return await RequestClient.GetAPIAsync<List<WardDto>>("wards");
        }
        public async Task<List<WardDto>> GetListAsync(WardFilterPagingDto filter)
        { 
            return await RequestClient.PostAPIAsync<List<WardDto>>("wards/filter", filter);
        }

        public async Task<WardDto> CreateAsync(CreateUpdateWardDto input)
        {
            return await RequestClient.PostAPIAsync<WardDto>("wards", input);
        }

        public async Task<WardDto> UpdateAsync(CreateUpdateWardDto input, Guid id)
        {
            return await RequestClient.PutAPIAsync<WardDto>($"wards/{id}" , input);
        }

        public async Task DeleteAsync(Guid id)
        { 
            await RequestClient.DeleteAPIAsync<Task>($"wards/{id}");
        }
    }
}