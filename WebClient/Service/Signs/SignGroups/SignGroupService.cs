using Contract.Signs.SignGroups;
using Contract.Specialties;
using Syncfusion.Blazor.Inputs;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebClient.RequestHttp;

namespace WebClient.Service.Signs.SignGroups
{
    public class SignGroupService : ISignGroupService
    {
        public async Task<SignGroupDto> CreateAsync(CreateUpdateSignGroupDto input)
        {
            return await RequestClient.PostAPIAsync<SignGroupDto>($"sign-groups", input);
        }

        public async Task DeleteAsync(int id)
        {
            await RequestClient.DeleteAPIAsync<SignGroupDto>($"sign-groups/{id}");
        }

        public async Task<List<SignGroupDto>> GetAllAsync()
        {
            return await RequestClient.GetAPIAsync<List<SignGroupDto>>($"sign-groups");
        }

        public async Task<SignGroupDto> GetByIdAsync(int id)
        {
            return await RequestClient.GetAPIAsync<SignGroupDto>($"sign-groups/{id}");
        }

        public async Task<SignGroupDto> UpdateAsync(CreateUpdateSignGroupDto input, int id)
        {
            return await RequestClient.PutAPIAsync<SignGroupDto>($"sign-groups/{id}", input);
        }
    }
}
