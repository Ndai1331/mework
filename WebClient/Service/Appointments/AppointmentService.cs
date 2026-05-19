using Contract;
using Contract.Appointments;
using Contract.AppointmentServices;
using WebClient.RequestHttp;

namespace WebClient.Service.Appointments
{
    public class AppointmentService : IAppointmentService
    {
        public AppointmentService()
        {

        }

        public async Task<ApiResponseBase<List<AppointmentDto>>> GetListAsync(BaseFilterByDateTimeDto input)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<List<AppointmentDto>>>("appointments/filters", input);
        }

        public async Task<ApiResponseBase<AppointmentDto>> CreateAsync(CreateAppointmentDto input)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<AppointmentDto>>("appointments", input);
        }

        public async Task<ApiResponseBase<AppointmentDto>> UpdateAsync(UpdateAppointmentDto input, Guid id)
        {
            return await RequestClient.PutAPIAsync<ApiResponseBase<AppointmentDto>>($"appointments/{id}", input);

        }

        public async Task<ApiResponseBase<AppointmentDto>> DeleteAsync(Guid id)
        {
            return await RequestClient.DeleteAPIAsync<ApiResponseBase<AppointmentDto>>($"appointments/{id}");
        }

        public async Task<ApiResponseBase<AppointmentDto>> GetByIdAsync(Guid id)
        {
            return await RequestClient.GetAPIAsync<ApiResponseBase<AppointmentDto>>($"appointments/{id}");
        }

        public Task<ApiResponseBase<AppointmentDto>> UpdateAsync(UpdateAppointmentDto input, string transactionId)
        {
            throw new NotImplementedException();
        }

        public async Task<ApiResponseBase<byte[]>> ExportExcel(BaseFilterByDateTimeDto filters)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<byte[]>>("appointments/export-excel", filters);
        }
    }
}
