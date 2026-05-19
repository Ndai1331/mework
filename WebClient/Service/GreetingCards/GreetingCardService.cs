using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Contract.GreetingCards;
using Domain.GreetingCards;
using WebClient.RequestHttp;

namespace WebClient.Service.GreetingCards
{
    public class GreetingCardService : IGreetingCardService
    {
        public async Task<List<GreetingCard>> GetListAsync()
        {
            return await RequestClient.GetAPIAsync<List<GreetingCard>>("greeting-card");

        }

        public async Task<GreetingCard> CreateAsync(GreetingCard input)
        {
            return await RequestClient.PostAPIAsync<GreetingCard>("greeting-card",input);
        }

        public async  Task<GreetingCard> UpdateAsync(GreetingCard input)
        {
            return await RequestClient.PutAPIAsync<GreetingCard>($"greeting-card",input);
        }

        public async Task DeleteAsync(Guid id)
        {
            await RequestClient.DeleteAPIAsync<Task>($"greeting-card/{id}");
        }
    }
}