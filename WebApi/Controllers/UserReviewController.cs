using Application.UserReviews;
using Contract;
using Contract.UserReviews;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/user-review/")]
    [Authorize]
    public class UserReviewController : IUserReviewService
    {
        public UserReviewService _userReviewService;
        public UserReviewController( UserReviewService userReviewService)
        {
            _userReviewService = userReviewService;
        }

        [HttpPost]
        [Route("get-list-with-nav-properties")]
        public async Task<List<UserReviewWithNavigationPropertiesDto>> GetListWithNavigationPropertiesAsync(UserReviewFilter filter)
        {
          return  await _userReviewService.GetListWithNavigationPropertiesAsync(filter);
        }


        [HttpPost]
        [Route("get-list")]
        public async Task<ApiResponseBase<List<UserReviewDto>>> GetListAsync(UserReviewFilter filter)
        {
            return  await _userReviewService.GetListAsync(filter);
        }


        [HttpPost]
        [Route("get-report")]
        public async Task<ApiResponseBase<UserReviewReportDto>> GetReportAsync(UserReviewFilter filter)
        {
            return  await _userReviewService.GetReportAsync(filter);
        }

        


        [HttpPost]
        public async Task<UserReviewDto> CreateAsync(CreateUpdateUserReviewDto input)
        {
            return await _userReviewService.CreateAsync(input);
        }

        [HttpPatch]
        public Task<UserReviewDto> UpdateAsync(CreateUpdateUserReviewDto input, Guid id)
        {
            throw new NotImplementedException();
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(Guid id)
        {
             await _userReviewService.DeleteAsync(id);
        }
    }
}