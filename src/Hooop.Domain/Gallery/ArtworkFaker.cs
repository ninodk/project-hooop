using Bogus;
using Hooop.Domain.Auctions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Gallery
{
    public class ArtworkFaker: Faker<Artwork>
    {
        public ArtworkFaker()
        {
            /*
            CustomInstantiator(a => new Artwork(
                a.Commerce.ProductName(),
                a.Lorem.Paragraph(5),
                new CategoryFaker(),
                new AuctionFaker(),
                Marketstatus.Listed,
                //new UserFaker()
                ));
            RuleFor(a => a.Id, a => a.Random.Int(1));
            UseSeed(1337);
            */
        }
    }
}
