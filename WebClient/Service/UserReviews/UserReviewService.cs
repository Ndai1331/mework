using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Contract;
using Contract.Identity.UserManager;
using Contract.UserReviews;
using WebClient.RequestHttp;

namespace WebClient.Service.UserReviews
{
    public class UserReviewService : IUserReviewService
    {
        public async Task<List<UserReviewWithNavigationPropertiesDto>> GetListWithNavigationPropertiesAsync(UserReviewFilter filter)
        {
            return await RequestClient.PostAPIAsync<List<UserReviewWithNavigationPropertiesDto>>("user-review/get-list-with-nav-properties",filter);
        }

        public async Task<ApiResponseBase<List<UserReviewDto>>> GetListAsync(UserReviewFilter filter)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<List<UserReviewDto>>>("user-review/get-list",filter);
        }

        public async Task<ApiResponseBase<UserReviewReportDto>> GetReportAsync(UserReviewFilter filter)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<UserReviewReportDto>>("user-review/get-report",filter);
        }

        public async Task<UserReviewDto> CreateAsync(CreateUpdateUserReviewDto input)
        {
            return await RequestClient.PostAPIAsync<UserReviewDto>("user-review",input);
        }

        public Task<UserReviewDto> UpdateAsync(CreateUpdateUserReviewDto input, Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task DeleteAsync(Guid id)
        {
             await RequestClient.DeleteAPIAsync<Task>($"user-review/{id}");
        }
    }
}