using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Contract.GreetingCards;
using Core.Const;
using Core.Exceptions;
using Domain.GreetingCards;
using SqlServ4r.Repository.GreetingCards;
using Volo.Abp.DependencyInjection;

namespace Application.GreetingCards
{
    public class GreetingCardService : ServiceBase,IGreetingCardService,ITransientDependency
    {
        public GreetingCardRepository _greetingCardRepository;
        public GreetingCardService(GreetingCardRepository greetingCardRepository)
        {
            _greetingCardRepository = greetingCardRepository;
        }
        
        public async Task<List<GreetingCard>> GetListAsync()
        {
            return await _greetingCardRepository.ToListAsync();
        }

        public async Task<GreetingCard> CreateAsync(GreetingCard input)
        { 
            await _greetingCardRepository.AddAsync(input);
            return input;
        }

        public async Task<GreetingCard> UpdateAsync(GreetingCard input)
        {
           var item =  await _greetingCardRepository
                .FirstOrDefaultAsync(x => x.Id == input.Id);

           if (item == null) throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);

           var card = ObjectMapper.Map(input, item);
           
           await _greetingCardRepository
               .UpdateAsync(card);
           return input;
        }

        public async Task DeleteAsync(Guid id)
        {
            var item =  await _greetingCardRepository
                .FirstOrDefaultAsync(x => x.Id == id);
            if (item == null) throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            _greetingCardRepository.Remove(item);
        }
    }
}