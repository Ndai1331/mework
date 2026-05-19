using Contract;
using Contract.DoctorInfos;
using Contract.DoctorServices;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using WebClient.RequestHttp;

namespace WebClient.Service.DoctorServices
{
    public class DoctorServiceService : IDoctorServiceService
    {
		public async Task<List<DoctorServiceDto>> GetListByDoctorIdAsync(Guid doctorId)
		{
			return await RequestClient.GetAPIAsync<List<DoctorServiceDto>>($"doctorInfos/service/{doctorId}");
		}
    }
}
