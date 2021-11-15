using Ardalis.GuardClauses;
using Hooop.Domain.Common;
using Hooop.Domain.Gallery;
using Hooop.Domain.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Auctions
{
    public class Event : Entity
    {
        public EventType EventType { get; set; }
        public Money Price { get; set; }
        public User From { get; set; }
        public User To { get; set; }
        public DateTime Date { get; set; }
        public Artwork Artwork { get; set; }

        public Event(Money price, User from, User to, DateTime date, EventType eventType, Artwork artwork)
        {
            Price = Guard.Against.Null(price, nameof(price));
            From = Guard.Against.Null(from, nameof(from));
            To = Guard.Against.Null(to, nameof(to));
            Date = Guard.Against.Null(date, nameof(date));
            EventType = Guard.Against.Null(eventType, nameof(eventType));
            Artwork = Guard.Against.Null(artwork, nameof(artwork));
        }
    }
}
