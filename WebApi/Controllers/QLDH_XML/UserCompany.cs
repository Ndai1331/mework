using Contract.Identity.UserManager;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    [ApiController]
    [Route("api/user-companies/")]
    [Authorize]
	public class UserCompanyController
    {
        private IUserManagerService _userManagerService;
        public UserCompanyController(IUserManagerService userManagerService)
        {
            _userManagerService = userManagerService;
        }
        
        [HttpPost]
        public async Task<List<UserWithNavigationPropertiesDto>> GetUserCompanyListWithNavigationAsync(UserCompanyFilter filter)
        {
            return await _userManagerService.GetUserCompanyListWithNavigationAsync(filter); 
        }
	}
}