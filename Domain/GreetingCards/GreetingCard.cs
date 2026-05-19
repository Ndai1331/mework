using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.GreetingCards
{
    public class GreetingCard
    {
        public Guid Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string? URL { get; set; }
        public string? Content { get; set; }
        public DateTime CreationTime { get; set; }
    }
}