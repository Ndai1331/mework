using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Contract.DocumentFiles;
using Contract.SigningFiles;

namespace Contract.SignServices
{
    public interface ISignService
    {
        Task<ApiResponseBase<DocumentFileDto>> Sign(UserSignRequest signingFileRequest);
        Task<ApiResponseBase<List<DocumentFileDto>>> SignMultifile(List<UserSignRequest> signingFileRequest);
    }
}
