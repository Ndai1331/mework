using Contract;
using Contract.AppHistories;
using Contract.DocumentFiles;
using Contract.SigningFiles;
using Contract.Units;
using WebClient.RequestHttp;

namespace WebClient.Service.SigningFiles
{
    public class SigningFileService : ISigningFileService
    {
        public async Task<ApiResponseBase<SigningFileResponseDto>> GetListAsync(SignFileFilterPagingDto req)
        {
            var datas = await RequestClient.PostAPIAsync<ApiResponseBase<SigningFileResponseDto>>(
                "signing-file/get-list-sign-file",
                req);

            return datas;
        }

        public async Task<bool> SendNotificationForDepartmentUsersAndDefineUsers(
            List<SigningFileRequest> requests
        )
        {
            return await RequestClient.PostAPIAsync<bool>(
                "signing-file/send-notifications-user",
                requests
            );
        }

        public async Task<ApiResponseBase<DocumentFileDto>> Sign(UserSignRequest request)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<DocumentFileDto>>(
                "signing-file/sign",
                request
            );
        }

        public async Task<ApiResponseBase<List<DocumentFileDto>>> SignMultifile(List<UserSignRequest> request)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<List<DocumentFileDto>>>(
                "signing-file/multiple-sign",
                request
            );
        }

        public async Task<ApiResponseBase<string>> GetUrl(Guid
            id)
        {
            return await RequestClient.GetAPIAsync<ApiResponseBase<string>>($"signing-file/get-url?id={id}");
        }

    }
}
