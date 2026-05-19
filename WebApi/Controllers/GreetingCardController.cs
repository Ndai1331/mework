using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.GreetingCards;
using Contract.GreetingCards;
using Domain.GreetingCards;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/greeting-card/")]
    [Authorize]
    public class GreetingCardController : IGreetingCardService
    {
        public GreetingCardService _greetingCardService;
        public GreetingCardController(GreetingCardService greetingCardService)
        {
            _greetingCardService = greetingCardService;
        }
        [HttpGet]
        public async Task<List<GreetingCard>> GetListAsync()
        {
            return await _greetingCardService.GetListAsync();
        }
        [HttpPost]
        public async Task<GreetingCard> CreateAsync(GreetingCard input)
        {
            return await _greetingCardService.CreateAsync(input);
        }
        
        [HttpPut]
        public async Task<GreetingCard> UpdateAsync(GreetingCard input)
        {
            return await _greetingCardService.UpdateAsync(input);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(Guid id)
        {
             await _greetingCardService.DeleteAsync(id);
        }
    }
}