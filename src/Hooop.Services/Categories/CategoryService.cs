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

            category.Name = model.Name;
            category.Description = model.Description;

            _dbContext.Entry(category).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync();

            response.CategoryId = category.Id;

            return response;
        }

        public async Task<CategoryResponse.Edit> EditImageAsync(CategoryRequest.Edit request)
        {
            CategoryResponse.Edit response = new();
            var category = _categories.SingleOrDefault(x => x.Id == request.CategoryId);

            var model = request.Category;

            var imageFilename = Guid.NewGuid().ToString();
            var imagePath = $"{storageService.StorageBaseUri}{imageFilename}";

            category.FeatureImage = imagePath;

            var uploadUri = storageService.CreateUploadUri(imageFilename);

            _dbContext.Entry(category).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync();

            response.CategoryId = category.Id;
            response.UploadUri = uploadUri;

            return response;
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
