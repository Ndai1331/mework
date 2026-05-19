using System.Net.Http.Headers;
using System.Text;
using Application.Firebases;
using Contract;
using Contract.Firebases;
using Google.Apis.Auth.OAuth2;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using Newtonsoft.Json;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/firebases/")]
    [Authorize]
    public class FirebaseController 
    {
        private FirebaseService _firebaseService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public FirebaseController(FirebaseService firebaseService, IWebHostEnvironment webHostEnvironment)
        {
            _firebaseService = firebaseService;
            _webHostEnvironment = webHostEnvironment;

        }

        [HttpPost]
        public async Task<ApiResponseBase<string>> PushNotificationAsync(PushNotificationDto request)
        {
           return  await _firebaseService.PushNotificationAsync(request);
        }


        //#endregion
    }
}