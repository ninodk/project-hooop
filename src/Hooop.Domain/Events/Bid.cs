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
    public class Bid : Event
    {
        /*
        public User User { get; set; }
        
        */
        public Auction Auction { get; set; }
        public Money Amount { get; set; }

        public Bid()
        {

        }

        public Bid(EventType eventType, User from, Artwork artwork, Money amount)
            : base(eventType, from, artwork)
        {
            Amount = Guard.Against.Null(amount, nameof(amount));
        }

        public Bid(EventType eventType, User from, Artwork artwork, Money amount, Auction auction)
            : base(eventType, from, artwork)
        {
            Amount = Guard.Against.Null(amount, nameof(amount));
            Auction = Guard.Against.Null(auction, nameof(auction));
        }
    }
}
