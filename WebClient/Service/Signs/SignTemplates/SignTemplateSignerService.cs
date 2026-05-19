using Contract.Signs.SignTemplates;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebClient.RequestHttp;

namespace WebClient.Service.Signs.SignTemplates
{
    public class SignTemplateSignerService : ISignTemplateSignerService
    {
        public async Task<List<SignTemplateSignerDto>> GetBySignTemplateIdAsync(int signTemplateId)
        {
            return await RequestClient.GetAPIAsync<List<SignTemplateSignerDto>>($"sign-template-signers/{signTemplateId}");
        }
    }
}
