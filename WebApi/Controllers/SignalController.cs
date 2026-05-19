using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/signal/")]
  
    public class SignalController
    {
        [HttpGet]
        [Route("check-connect")]
        public string CheckConnect()
        {
            return "Ok";
        }
    }
}