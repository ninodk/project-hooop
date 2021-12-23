using Bogus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Gallery
{
    public class CategoryFaker : Faker<Category>
    {
        public CategoryFaker()
        {
            CustomInstantiator(c => new Category(
                c.Commerce.ProductName(),
                c.Lorem.Paragraph(5),
                c.Image.PicsumUrl()
                ));
            RuleFor(c => c.Id, c => c.Random.Int(1));
            //UseSeed(1337);
        }
    }
}
