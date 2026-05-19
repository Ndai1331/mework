using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Contract.UserReviews
{
    public interface IUserReviewService
    {
        Task<List<UserReviewWithNavigationPropertiesDto>> GetListWithNavigationPropertiesAsync(UserReviewFilter filter);
        Task<ApiResponseBase<List<UserReviewDto>>> GetListAsync(UserReviewFilter filter);
        Task<ApiResponseBase<UserReviewReportDto>> GetReportAsync(UserReviewFilter filter);
        Task<UserReviewDto> CreateAsync(CreateUpdateUserReviewDto input);
        Task<UserReviewDto> UpdateAsync(CreateUpdateUserReviewDto input,Guid id);
        Task DeleteAsync(Guid id);
    }
}