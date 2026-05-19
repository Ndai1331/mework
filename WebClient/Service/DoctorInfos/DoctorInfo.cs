using Contract;
using Contract.DoctorInfos;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using WebClient.RequestHttp;

namespace WebClient.Service.DoctorInfos
{
    public class DoctorInfoService
    {
        public async Task<List<DoctorInfoDto>> GetListAsync()
        {
            return await RequestClient.GetAPIAsync<List<DoctorInfoDto>>("doctorInfos");
        }

		public async Task<List<DoctorInfoWithNavigationDto>> GetListWithNavigationProperties()
		{
			return await RequestClient.GetAPIAsync<List<DoctorInfoWithNavigationDto>>("doctorInfos/navigation");
		}
		public async Task<List<DoctorInfoWithNavigationDto>> GetListWithNavigationPropertiesFilter(string filter = "")
		{
			return await RequestClient.GetAPIAsync<List<DoctorInfoWithNavigationDto>>($"doctorInfos/navigation-filter/{filter}" );
		}
        
        
		public async Task<DoctorInfoWithNavigationDto> GetWithNavigationPropertiesById(Guid id)
		{
			return await RequestClient.GetAPIAsync<DoctorInfoWithNavigationDto>($"doctorInfos/{id}");
		}
        
		public async Task<DoctorInfoWithNavigationDto> GetWithNavigationPropertiesByUserId(Guid id)
		{
			return await RequestClient.GetAPIAsync<DoctorInfoWithNavigationDto>($"doctorInfos/user/{id}");
		}

		public async Task<DoctorInfoDto> UpdateAsync(CreateUpdateDoctorInfoWithNavigationDto input, Guid id)
        {
            return await RequestClient.PutAPIAsync<DoctorInfoDto>($"doctorInfos/{id}", input);
        }

        public async Task<List<DoctorInfoWithNavigationDto>> GetTopRateDoctorAsync()
        {
            return await RequestClient.GetAPIAsync<List<DoctorInfoWithNavigationDto>>($"doctorInfos/top-rate-doctor");
        }

        public async Task<DoctorInfoDto> CreateAsync(CreateUpdateDoctorInfoWithNavigationDto input)
        {
            return await RequestClient.PostAPIAsync<DoctorInfoDto>($"doctorInfos", input);
        }
    }
}
