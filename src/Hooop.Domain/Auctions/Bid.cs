using Ardalis.GuardClauses;
using Hooop.Domain.Common;
using Hooop.Domain.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Auctions
{
    public class Bid
    {
        public User User { get; set; }
        public Money Amount { get; set; }
        public Auction Auction { get; set; }
        public Bid(User user, Money amount, Auction auction)
        {
            User = Guard.Against.Null(user, nameof(user));
            Amount = Guard.Against.Null(amount, nameof(amount));
            Auction = Guard.Against.Null(auction, nameof(auction));
        }
    }
}
