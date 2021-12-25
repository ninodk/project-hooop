using Hooop.Domain.Gallery;
using Hooop.Persistence;
using Hooop.Services.Common;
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

        public CategoryService(ArtworkDbContext dbContext, IStorageService storageService)
        {
            _dbContext = dbContext;
            _categories = dbContext.Categories;
            this.storageService = storageService;
        }

        private readonly ArtworkDbContext _dbContext;
        private readonly DbSet<Category> _categories;
        private readonly IStorageService storageService;

        public async Task<CategoryResponse.Create> CreateAsync(CategoryRequest.Create request)
        {
            CategoryResponse.Create response = new();
            var model = request.Category;

            var imageFilename = Guid.NewGuid().ToString();
            var imagePath = $"{storageService.StorageBaseUri}{imageFilename}";

            var category = new Category(model.Name, model.Description, imagePath);
            _categories.Add(category);
            await _dbContext.SaveChangesAsync();

            var uploadUri = storageService.CreateUploadUri(imageFilename);

            response.CategoryId = category.Id;
            response.UploadUri = uploadUri;

            return response;
        }

        public Task DeleteAsync(CategoryRequest.Delete request)
        {
            throw new NotImplementedException();
        }

        public async Task<CategoryResponse.Edit> EditAsync(CategoryRequest.Edit request)
        {
            CategoryResponse.Edit response = new();
            var category =  _categories.SingleOrDefault(x => x.Id == request.CategoryId);

            var model = request.Category;

            // You could use a Product.Edit method here.
            category.Name = model.Name;
            category.Description = model.Description;
            category.FeatureImage = model.FeatureImage;

            response.CategoryId = category.Id;
            _dbContext.Entry(category).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync();
            return response;
        }

        public async Task<CategoryResponse.GetDetail> GetDetailAsync(CategoryRequest.GetDetail request)
        {
            CategoryResponse.GetDetail response = new();
            response.Category = _categories.Select(x => new CategoryDTO.Detail
            {
                Id = x.Id,
                Name = x.Name,
                FeatureImage = x.FeatureImage,
                Description = x.Description,
            }).SingleOrDefault(x => x.Id == request.CategoryId);
            return response;
        }

        public async Task<CategoryResponse.GetIndex> GetIndexAsync(CategoryRequest.GetIndex request)
        {
            CategoryResponse.GetIndex response = new();
            response.Categories = _categories.Select(x => new CategoryDTO.Index
            {
                Id = x.Id,
                Name = x.Name,
                FeatureImage = x.FeatureImage,
            }).ToList();
            return response;
        }

        public async Task<CategoryResponse.GetList> GetListAsync()
        {
            CategoryResponse.GetList response = new();
            response.CategoryList = _categories.Select(x => new CategoryDTO.List
            {
                Id = x.Id,
                Name = x.Name,
            }).ToList();

            return response;
        }
    }
}
