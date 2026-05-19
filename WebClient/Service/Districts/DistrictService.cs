using Contract.Districts;
using WebClient.RequestHttp;

namespace WebClient.Service.Districts
{
    public class DistrictService : IDistrictService
    {
        public DistrictService()
        {
            
        }

        public async Task<DistrictDto> GetByIdAsync(Guid id)
        {
            return await RequestClient.GetAPIAsync<DistrictDto>($"districts/get-by-id/{id}");
        }

        public async Task<List<DistrictDto>> GetListAsync(Guid? provinceId)
        {
            return await RequestClient.GetAPIAsync<List<DistrictDto>>($"districts/{(provinceId.HasValue ? provinceId.Value : Guid.Empty)}");
        }
        public async Task<List<DistrictDto>> GetListAsync(DistrictFilterPagingDto filter)
        {
            return await RequestClient.PostAPIAsync<List<DistrictDto>>("districts/filter", filter);
        }

        public async Task<DistrictDto> CreateAsync(CreateUpdateDistrictDto input)
        {
            return await RequestClient.PostAPIAsync<DistrictDto>("districts", input);
        }

        public async Task<DistrictDto> UpdateAsync(CreateUpdateDistrictDto input, Guid id)
        {
            return await RequestClient.PutAPIAsync<DistrictDto>($"districts/{id}" , input);
        }

        public async Task DeleteAsync(Guid id)
        { 
            await RequestClient.DeleteAPIAsync<Task>($"districts/{id}");
        }
    }
}