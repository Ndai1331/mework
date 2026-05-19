using Contract.Signs.SignTemplates;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebClient.RequestHttp;

namespace WebClient.Service.Signs.SignTemplates
{
    public class SignTemplateDepartmentService : ISignTemplateDepartmentService
    {
        public async Task<List<SignTemplateDepartmentDto>> GetBySignTemplateIdAsync(int signTemplateId)
        {
            return await RequestClient.GetAPIAsync<List<SignTemplateDepartmentDto>>($"sign-template-departments/{signTemplateId}");
        }
    }
}
