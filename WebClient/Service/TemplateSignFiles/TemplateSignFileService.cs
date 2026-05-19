using Contract;
using Contract.TemplateSignFiles;
using WebClient.RequestHttp;

namespace WebClient.Service.TemplateSignFiles
{
    public class TemplateSignFileService : ITemplateSignFileService
    {
        public async Task<ApiResponseBase<List<TemplateSignFileDto>>> GetListAsync(TemplateSignFilePagingDto req)
        {
            var datas = await RequestClient.PostAPIAsync<ApiResponseBase<List<TemplateSignFileDto>>>(
                "template-sign-files/list",
                req);

            return datas;
        }

        public async Task<ApiResponseBase<bool>> CreateAsync(TemplateSignFileRequest input)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<bool>>(
                "template-sign-files/create",
                input
            );
        }

        public async Task<ApiResponseBase<TemplateSignFileWithNavigationPropertiesDto>> GetById(Guid
            id)
        {
            return await RequestClient.GetAPIAsync<ApiResponseBase<TemplateSignFileWithNavigationPropertiesDto>>($"template-sign-files/{id}");
        }

        public async Task<ApiResponseBase<bool>> UpdateAsync(TemplateSignFileRequest input)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<bool>>(
                "template-sign-files/update",
                input
            );
        }

        public async Task<ApiResponseBase<bool>> DeleteAsync(Guid id)
        {
            return await RequestClient.DeleteAPIAsync<ApiResponseBase<bool>>($"template-sign-files/{id}");
        }
    }
}
