using Contract.Signs.SignTemplates;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebClient.RequestHttp;

namespace WebClient.Service.Signs.SignTemplates
{
    public class SignTemplateService : ISignTemplateService
    {
        public async Task<SignTemplateDto> CreateAsync(CreateUpdateSignTemplateDto input)
        {
            return await RequestClient.PostAPIAsync<SignTemplateDto>($"sign-templates", input);
        }

        public async Task DeleteAsync(int id)
        {
            await RequestClient.DeleteAPIAsync<SignTemplateDto>($"sign-templates/{id}");
        }

        public async Task<List<SignTemplateDto>> GetAllAsync(SignTemplateFilter? filter = null)
        {
            return await RequestClient.PostAPIAsync<List<SignTemplateDto>>($"sign-templates/search", filter);
        }

        public async Task<SignTemplateDto> GetByIdAsync(int id)
        {
            return await RequestClient.GetAPIAsync<SignTemplateDto>($"sign-templates/{id}");
        }

        public async Task<SignTemplateDto> UpdateAsync(CreateUpdateSignTemplateDto input, int id)
        {
            return await RequestClient.PutAPIAsync<SignTemplateDto>($"sign-templates/{id}", input);
        }
    }
}
