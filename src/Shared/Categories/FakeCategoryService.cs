using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bogus;

namespace Hooop.Shared.Categories
{
    public class FakeCategoryService : ICategoryService
    {
        private static readonly List<CategoryDTO.Index> _categories = new();
        static FakeCategoryService()
        {
            var catID = 0;
            var faker = new Faker<CategoryDTO.Index>("nl")
                .UseSeed(2021)
                .RuleFor(x => x.Name, f =>
                {
                    ++catID;
                    return f.Commerce.Categories(1).ToString() + catID;
                })
                .RuleFor(x => x.Description, f => f.Commerce.ProductDescription())
                .RuleFor(x => x.FeatureImage, f => f.Image.PicsumUrl());
            _categories = faker.Generate(4);
        }

        public Task<IEnumerable<CategoryDTO.Index>> GetIndexAsync()
        {
            return Task.FromResult(_categories.Select(x => new CategoryDTO.Index
            {
                Name = x.Name,
                Description = x.Description,
                FeatureImage = x.FeatureImage
            }));
        }

        public Task<CategoryDTO.Index> GetDetailAsync(string catergoryName)
        {
            return Task.FromResult(_categories.Single(x => x.Name == catergoryName));
        }
    }
}
