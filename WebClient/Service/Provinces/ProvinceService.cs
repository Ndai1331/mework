using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Contract.Districts;
using Contract.Provinces;
using Contract.ProvinceServices;
using WebClient.RequestHttp;

namespace WebClient.Service.Provinces
{
    public class ProvinceService : IProvinceService
    {
        public ProvinceService()
        {
            
        }
        public async Task<ProvinceDto> GetByIdAsync(Guid id)
        {
            return await RequestClient.GetAPIAsync<ProvinceDto>($"provinces/get-by-id/{id}");
        }
        public async Task<List<ProvinceDto>> GetListAsync()
        {
            return await RequestClient.GetAPIAsync<List<ProvinceDto>>("provinces");
        }
        
        public async Task<List<ProvinceDto>> GetListAsync(ProvinceFilterPagingDto filter)
        {
            return await RequestClient.PostAPIAsync<List<ProvinceDto>>("provinces/filter", filter);
        }

        public async Task<ProvinceDto> CreateAsync(CreateUpdateProvinceDto input)
        {
            return await RequestClient.PostAPIAsync<ProvinceDto>("provinces", input);
        }

        public async Task<ProvinceDto> UpdateAsync(CreateUpdateProvinceDto input, Guid id)
        {
            return await RequestClient.PutAPIAsync<ProvinceDto>($"provinces/{id}" , input);
        }

        public async Task DeleteAsync(Guid id)
        { 
            await RequestClient.DeleteAPIAsync<Task>($"provinces/{id}");
        }
    }
}