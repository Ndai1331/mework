using System;
using Domain.GreetingCards;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.GreetingCards
{
    public class GreetingCardRepository :  GenericRepository<GreetingCard, Guid>, ITransientDependency
    {
        public GreetingCardRepository([NotNull] DreamContext context) : base(context)
        {
        }
    }
}