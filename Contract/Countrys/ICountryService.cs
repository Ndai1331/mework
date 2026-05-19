using Contract.Countrys;

namespace Contract.CountryServices
{
    public interface ICountryService
    {
        Task<CountryDto> CreateAsync(CreateUpdateCountryDto input);
        Task<CountryDto> UpdateAsync(CreateUpdateCountryDto input,Guid id);
        Task DeleteAsync(Guid id);
        Task<List<CountryDto>> GetListAsync();
        

    }
}