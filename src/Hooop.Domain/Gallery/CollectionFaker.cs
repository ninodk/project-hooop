using Bogus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Gallery
{
    public class CollectionFaker : Faker<Collection>
    {
        public List<Artwork> Artworks { get; set; } = new();
        public CollectionFaker()
        {
            
            CustomInstantiator(c => new Collection(
                c.Commerce.ProductName(),
                c.Lorem.Paragraph(3),
                c.Internet.Avatar(),
                c.Image.PicsumUrl(),
                c.Image.PicsumUrl(),
                c.Image.PicsumUrl(),
                new UserFaker()
                ));
            RuleFor(c => c.Id, c => c.Random.Int(1));
            UseSeed(1337);
        }
    }
}
