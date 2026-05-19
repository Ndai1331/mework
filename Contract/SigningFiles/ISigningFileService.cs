using Contract.DocumentFiles;

namespace Contract.SigningFiles
{
    public interface ISigningFileService
    {
        Task<bool> SendNotificationForDepartmentUsersAndDefineUsers(
            List<SigningFileRequest> requests
        );

        Task<ApiResponseBase<SigningFileResponseDto>> GetListAsync(SignFileFilterPagingDto req);
        Task<ApiResponseBase<string>> GetUrl(Guid id);
    }
}
