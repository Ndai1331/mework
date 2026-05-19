using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Contract.TaskFiles
{
    public interface ITaskFileService
    {
        Task<TaskFileDto> CreateAsync(CreateUpdateTaskFileDto input);
        Task<TaskFileDto> UpdateAsync(CreateUpdateTaskFileDto input,Guid id);
        Task DeleteAsync(Guid id);
        Task<List<TaskFileDto>> GetListAsync();
    }
}