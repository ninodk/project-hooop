using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bogus;

namespace Hooop.Shared.Categories
{
    public class FakeCategoryService : ICategoryService
    {
        private static readonly List<CategoryDTO.Detail> _categories = new();
        static FakeCategoryService()
        {
            var catID = 0;
            var faker = new Faker<CategoryDTO.Detail>("nl")
                .UseSeed(2021)
                .RuleFor(x => x.Id, _ => ++catID)
                .RuleFor(x => x.Name, f => f.Commerce.Categories(1).ToString() + catID)
                .RuleFor(x => x.FeatureImage, f => f.Image.PicsumUrl())
                .RuleFor(x => x.Description, f => f.Commerce.ProductDescription());

            _categories = faker.Generate(4);
        }

        public Task<IEnumerable<CategoryDTO.Index>> GetIndexAsync()
        {
            return Task.FromResult(_categories.Select(x => new CategoryDTO.Index
            {
                Id = x.Id,
                Name = x.Name,
                FeatureImage = x.FeatureImage
            }));
        }

        public Task<CategoryDTO.Detail> GetDetailAsync(int id)
        {
            return Task.FromResult(_categories.Single(x => x.Id == id));
        }
    }
}
