using Ardalis.GuardClauses;
using Hooop.Domain.Auctions;
using Hooop.Domain.Common;
using Hooop.Domain.Gallery;
using Hooop.Domain.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Events
{
    public class Event : Entity
    {
        public EventType EventType { get; set; }
        //public Money Amount { get; set; }
        public User From { get; set; }
        //public User To { get; set; }
        public DateTime Date { get; set; }
        public Artwork Artwork { get; set; }

        public Event()
        {

        }

        public Event(EventType eventType, User from, Artwork artwork)
        {
            //Amount = Guard.Against.Null(amount, nameof(amount));
            From = Guard.Against.Null(from, nameof(from));
            //To = Guard.Against.Null(to, nameof(to));
            Date = DateTime.UtcNow;
            EventType = Guard.Against.Null(eventType, nameof(eventType));
            Artwork = Guard.Against.Null(artwork, nameof(artwork));
        }
    }
}
