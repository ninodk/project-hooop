using Bogus;
using Hooop.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Auctions
{
    public class AuctionFaker : Faker<Auction>
    {
        public AuctionFaker()
        {
            CustomInstantiator(a => new Auction(
                new Money(a.Random.Decimal(0, 200)),
                AuctionType.FixedPrice,
                AuctionStatus.Active,
                DateTime.UtcNow,
                DateTime.UtcNow.AddDays(14)
                ));
            RuleFor(a => a.Id, a => a.Random.Int(1));
            UseSeed(1337);
        }
    }
}
