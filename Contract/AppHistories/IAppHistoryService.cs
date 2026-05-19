using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Contract.AppHistories;

namespace Contract.AppHistories
{
    public interface IAppHistoryService
    {
        Task<List<AppHistoryDto>> GetListAsync();
        Task CreateAsync(CreateUpdateAppHistoryDto input);
        Task<AppHistoryDto> UpdateAsync(CreateUpdateAppHistoryDto input,Guid id);
    }
}