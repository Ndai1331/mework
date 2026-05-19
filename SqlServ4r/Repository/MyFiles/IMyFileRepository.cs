using Contract.MyFiles;
using Domain.MyFiles;

namespace SqlServ4r.Repository.MyFiles
{
    public interface IMyFileRepository
    {
        
        Task<List<MyFileWithNavProperties>> GetMyFiles(MyFileFilter filter);

    }
}