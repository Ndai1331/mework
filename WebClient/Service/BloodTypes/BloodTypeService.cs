using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Contract.BloodTypes;
using Contract.BloodTypeServices;
using WebClient.RequestHttp;

namespace WebClient.Service.BloodTypes
{
    public class BloodTypeService : IBloodTypeService
    {
        public BloodTypeService()
        {
            
        }
        
        public async Task<List<BloodTypeDto>> GetListAsync()
        {
            return await RequestClient.GetAPIAsync<List<BloodTypeDto>>("bloodType");
        }

        public async Task<BloodTypeDto> CreateAsync(CreateUpdateBloodTypeDto input)
        {
            return await RequestClient.PostAPIAsync<BloodTypeDto>("bloodType", input);

        }

        public async Task<BloodTypeDto> UpdateAsync(CreateUpdateBloodTypeDto input, Guid id)
        {
            return await RequestClient.PutAPIAsync<BloodTypeDto>($"bloodType/{id}" , input);

        }

        public async Task DeleteAsync(Guid id)
        { 
            await RequestClient.DeleteAPIAsync<Task>($"bloodType/{id}");
        }
    }
}