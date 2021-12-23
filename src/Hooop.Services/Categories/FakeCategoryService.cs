using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bogus;
using Hooop.Domain.Gallery;

namespace Hooop.Shared.Categories
{
    public class FakeCategoryService : ICategoryService
    {
        private static readonly List<Category> categories = new();
        static FakeCategoryService()
        {
            /*
            var catID = 0;
            var faker = new Faker<CategoryDTO.Detail>("nl")
                .UseSeed(2021)
                .RuleFor(x => x.Id, _ => ++catID)
                .RuleFor(x => x.Name, f => f.Commerce.Categories(1).ToString() + catID)
                .RuleFor(x => x.FeatureImage, f => f.Image.PicsumUrl())
                .RuleFor(x => x.Description, f => f.Commerce.ProductDescription());

            _categories = faker.Generate(4);
            */
            var categoryFaker = new CategoryFaker();
            categories = categoryFaker.Generate(6);
        }

        public async Task<CategoryResponse.GetIndex> GetIndexAsync(CategoryRequest.GetIndex request)
        {
            await Task.Delay(100);
            CategoryResponse.GetIndex response = new();
            response.Categories = categories.Select(x => new CategoryDTO.Index
            {
                Id = x.Id,
                Name = x.Name,
                FeatureImage = x.FeatureImage,
            }).ToList();
            return response;
        }

        public async Task<CategoryResponse.GetDetail> GetDetailAsync(CategoryRequest.GetDetail request)
        {
            await Task.Delay(100);
            CategoryResponse.GetDetail response = new();
            response.Category = categories.Select(x => new CategoryDTO.Detail
            {
                Id = x.Id,
                Name = x.Name,
                FeatureImage = x.FeatureImage,
                Description = x.Description,
            }).SingleOrDefault(x => x.Id == request.CategoryId);
            return response;
        }
        public async Task<CategoryResponse.Create> CreateAsync(CategoryRequest.Create request)
        {
            await Task.Delay(100);
            CategoryResponse.Create response = new();
            var model = request.Category;
            var category = new Category(model.Name, model.Description, model.FeatureImage)
            {
                Id = categories.Max(x => x.Id) + 1
            };
            categories.Add(category);
            response.CategoryId = category.Id;
            return response;
        }
        public async Task<CategoryResponse.Edit> EditAsync(CategoryRequest.Edit request)
        {
            await Task.Delay(100);
            CategoryResponse.Edit response = new();
            var category = categories.SingleOrDefault(x => x.Id == request.CategoryId);
            var model = request.Category;

            //Mogelijk methode Product.Edit kan hier gebruikt worden
            category.Name = model.Name;
            category.FeatureImage = model.FeatureImage;
            category.Description = model.Description;

            response.CategoryId = category.Id;
            return response;
        }

        public async Task DeleteAsync(CategoryRequest.Delete request)
        {
            await Task.Delay(100);
            var p = categories.SingleOrDefault(x => x.Id == request.CategoryId);
            categories.Remove(p);
        }

        public Task<CategoryResponse.GetList> GetListAsync()
        {
            throw new NotImplementedException();
        }
    }
}
