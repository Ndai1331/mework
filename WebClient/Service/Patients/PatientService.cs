using Contract;
using Contract.Identity.UserManager;
using WebClient.RequestHttp;

namespace WebClient.Service.Patients
{
    public class PatientService
    {
        public async Task<ApiResponseBase<UserDto>> CreateUserWithNavigationPropertiesAsync(CreateUserDto input)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<UserDto>>($"patients/create-user-with-roles", input);
        }

        public async Task<ApiResponseBase<UserDto>> UpdateUserWithNavigationPropertiesAsync(UpdateUserDto input, Guid id)
        {
            return await RequestClient.PutAPIAsync<ApiResponseBase<UserDto>>($"patients/create-user-with-roles/{id}", input);
        }
        
        public async Task<ApiResponseBase<UserDto>> CreateAsync(CreateUserDto input)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<UserDto>>($"patients", input);
        }

        public async Task<ApiResponseBase<UserDto>> UpdateAsync(UpdateUserDto input, Guid id)
        {
            return await RequestClient.PutAPIAsync<ApiResponseBase<UserDto>>($"patients/{id}", input);
        }

        public async Task<ApiResponseBase<UserDto>> DeleteAsync(Guid id)
        {
            return await RequestClient.DeleteAPIAsync<ApiResponseBase<UserDto>>($"patients/{id}");
        }

        public async Task<ApiResponseBase<List<UserDto>>> GetListByRoles(UserFilterPagingModel filter)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<List<UserDto>>>($"patients/filter", filter);
        }

        public async Task<ApiResponseBase<UserWithNavigationPropertiesDto>> GetWithNavigationProperties(Guid id)
        {
            return await RequestClient.GetAPIAsync<ApiResponseBase<UserWithNavigationPropertiesDto>>($"patients/detail/{id}");
        }
    }
}
