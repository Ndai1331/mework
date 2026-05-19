using Application.VNPays;
using Contract.VNPays;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/vnpay/")]
    [Authorize]
    public class VNPayController : IVNPayService
    {
        private VNPayService _vnPayService;
        public VNPayController(VNPayService wardService)
        {
            _vnPayService = wardService;
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<VNPayLogDto> CreateAsync(CreateUpdateVNPayLogDto input)
        {
            return await _vnPayService.CreateAsync(input);
        }
    }
}
