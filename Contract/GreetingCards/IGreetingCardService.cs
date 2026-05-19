using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.GreetingCards;

namespace Contract.GreetingCards
{
    public interface IGreetingCardService
    {
        Task<List<GreetingCard>> GetListAsync();
        Task<GreetingCard> CreateAsync(GreetingCard input);
        Task<GreetingCard> UpdateAsync(GreetingCard input);
        Task DeleteAsync(Guid id);
    }
}