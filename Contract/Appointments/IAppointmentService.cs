using Contract.Appointments;

namespace Contract.AppointmentServices
{
    public interface IAppointmentService
    {
        Task<ApiResponseBase<AppointmentDto>> CreateAsync(CreateAppointmentDto input);
        Task<ApiResponseBase<AppointmentDto>> UpdateAsync(UpdateAppointmentDto input,Guid id);
        Task<ApiResponseBase<AppointmentDto>> UpdateAsync(UpdateAppointmentDto input, string transactionId);
        Task<ApiResponseBase<AppointmentDto>> DeleteAsync(Guid id);
        Task<ApiResponseBase<List<AppointmentDto>>> GetListAsync(BaseFilterByDateTimeDto filters);
        Task<ApiResponseBase<AppointmentDto>> GetByIdAsync(Guid id);
    }
}
