using Contract.Specialties;
using WebClient.RequestHttp;

namespace WebClient.Service.Specialties
{
    public class SpecialtyService : ISpecialtyService
    {
        public async Task<SpecialtyDto> CreateAsync(CreateUpdateSpecialtyDto input)
        {
            return await RequestClient.PostAPIAsync<SpecialtyDto>($"specialties", input);
        }

        public async Task DeleteAsync(Guid id)
        {
            await RequestClient.DeleteAPIAsync<Task>($"specialties/{id}");
        }

        public async Task<List<SpecialtyDto>> GetListAsync()
        {
            return await RequestClient.GetAPIAsync<List<SpecialtyDto>>("specialties");
        }

        public async Task<SpecialtyDto> UpdateAsync(CreateUpdateSpecialtyDto input, Guid id)
        {
            return await RequestClient.PutAPIAsync<SpecialtyDto>($"specialties/{id}", input);
        }
    }
}
