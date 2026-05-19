using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Contract.AppConfigs;

namespace Contract.AppConfigs
{
    public interface IAppConfigService
    {
        Task<List<AppConfigDto>> GetListAsync();
        Task<AppConfigDto> GetAppliedConfigAsync();
        Task<AppConfigDto> CreateAsync(CreateUpdateAppConfigDto input);
        Task<AppConfigDto> UpdateAsync(CreateUpdateAppConfigDto input,Guid id);
        Task DeleteAsync(Guid id);

        Task ApplyConfig(Guid id);
        Task SwitchOffConfig(Guid id);
        Task<AppConfigDto> AppconfigActiveAsync();
    }
}