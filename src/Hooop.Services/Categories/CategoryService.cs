using Hooop.Domain.Gallery;
using Hooop.Persistence;
using Hooop.Shared.Categories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Services.Categories
{
    public class CategoryService : ICategoryService
    {

        public CategoryService(ArtworkDbContext dbContext)
        {
            _dbContext = dbContext;
            _categories = dbContext.Categories;
        }

        private readonly ArtworkDbContext _dbContext;
        private readonly DbSet<Category> _categories;

        public async Task<CategoryResponse.Create> CreateAsync(CategoryRequest.Create request)
        {
            CategoryResponse.Create response = new();
            var model = request.Category;
            var category = new Category(model.Name, model.Description, model.FeatureImage);
            _categories.Add(category);
            await _dbContext.SaveChangesAsync();
            response.CategoryId = category.Id;
            return response;
        }

        public Task DeleteAsync(CategoryRequest.Delete request)
        {
            throw new NotImplementedException();
        }

        public Task<CategoryResponse.Edit> EditAsync(CategoryRequest.Edit request)
        {
            throw new NotImplementedException();
        }

        public async Task<CategoryResponse.GetDetail> GetDetailAsync(CategoryRequest.GetDetail request)
        {
            CategoryResponse.GetDetail response = new();
            response.Category = await _categories.Select(x => new CategoryDTO.Detail
            {
                Id = x.Id,
                Name = x.Name,
                FeatureImage = x.FeatureImage,
                Description = x.Description,
            }).SingleOrDefaultAsync(x => x.Id == request.CategoryId);
            return response;
        }

        public async Task<CategoryResponse.GetIndex> GetIndexAsync(CategoryRequest.GetIndex request)
        {
            CategoryResponse.GetIndex response = new();
            response.Categories = await _categories.Select(x => new CategoryDTO.Index
            {
                Id = x.Id,
                Name = x.Name,
                FeatureImage = x.FeatureImage,
            }).ToListAsync();
            return response;
        }

        public async Task<CategoryResponse.GetList> GetListAsync()
        {
            CategoryResponse.GetList response = new();
            response.CategoryList = await _categories.Select(x => new CategoryDTO.List
            {
                Id = x.Id,
                Name = x.Name,
            }).ToListAsync();

            return response;
        }
    }
}
