using Hooop.Domain.Common;
using Hooop.Domain.Gallery;
using Hooop.Domain.Users;
using Hooop.Persistence;
using Hooop.Persistence.Data;
using Hooop.Services.Common;
using Hooop.Shared.Collections;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Services.Collections
{
    public class CollectionService : ICollectionService
    {
        private readonly IStorageService storageService;
        public CollectionService(ArtworkDbContext dbContext, IStorageService storageService)
        {
            _dbContext = dbContext;
            _collections = dbContext.Collections;
            this.storageService = storageService;
        }

        private readonly ArtworkDbContext _dbContext;
        private readonly DbSet<Collection> _collections;

        private IQueryable<Collection> GetCollectionById(int id) => _collections
            .AsNoTracking()
            .Where(c => c.Id == id);
        public async Task<CollectionResponse.Create> CreateAsync(CollectionRequest.Create request)
        {

            CollectionResponse.Create response = new();

            var model = request.Collection;
            var user = new Administrator(
                new Username("Nino", "De Kerpel"),
                new Address("Affligem", "Kerkweg 23", "1790", "Vlaams-Brabant", "Belgium"),
                "nino.dekerpel@hooopgallery.com",
                "+32492983964",
                new DateTime(2000, 5, 3),
                UserStatus.Active
                );
            var imageFilename = Guid.NewGuid().ToString();
            var LogoImagePath = $"{storageService.StorageBaseUri}{imageFilename}";
            //var BannerImagePath = $"{storageService.StorageBaseUri}{Guid.NewGuid()}";
            //var FeatureImagePath = $"{storageService.StorageBaseUri}{Guid.NewGuid()}";
            var collection = _collections.Add(new Collection(
                model.Name, 
                model.Description,
                LogoImagePath,
                model.FeatureImage,
                model.BannerImage, 
                model.ExternalLink, 
                user
                ));
            var uploadUriLogo = storageService.CreateUploadUri(imageFilename);
            await _dbContext.SaveChangesAsync();

            response.CollectionId = collection.Entity.Id;
            response.UploadUriLogo = uploadUriLogo; 
            return response;
        }

        public async Task DeleteAsync(CollectionRequest.Delete request)
        {
            _collections.RemoveIf(c => c.Id == request.CollectionId);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<CollectionResponse.Edit> EditAsync(CollectionRequest.Edit request)
        {
            CollectionResponse.Edit response = new();
            var collection = await GetCollectionById(request.CollectionId).SingleOrDefaultAsync();
            if(collection is not null)
            {
                var model = request.Collection;
                collection.Name = model.Name;
                collection.Description = model.Description;
                collection.LogoImage = model.LogoImage;
                collection.FeatureImage = model.FeatureImage;
                collection.ExternalLink = model.ExternalLink;
                collection.BannerImage = model.BannerImage;
                //user wordt niet aangepast
                _dbContext.Entry(collection).State = EntityState.Modified;
                await _dbContext.SaveChangesAsync();
                response.CollectionId = collection.Id;
            }

            return response;
        }

        public async Task<CollectionResponse.GetDetail> GetDetailAsync(CollectionRequest.GetDetail request)
        {
            Console.WriteLine("4e " + request.CollectionId);
            CollectionResponse.GetDetail response = new();
            response.Collection = await _collections.Select(x => new CollectionDTO.Detail
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                LogoImage = x.LogoImage,
                FeatureImage = x.FeatureImage,
                BannerImage = x.BannerImage,
                ExternalLink = x.ExternalLink,
                Username = x.User.GetUsername(),
            }).SingleOrDefaultAsync(x => x.Id == request.CollectionId);
            return response;
        }

        public async Task<CollectionResponse.GetIndex> GetIndexAsync(CollectionRequest.GetIndex request)
        {
            CollectionResponse.GetIndex response = new();
            response.Collections = await _collections.Select(x => new CollectionDTO.Index
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                LogoImage = x.LogoImage,
                FeatureImage = x.FeatureImage,
                BannerImage = x.BannerImage,
                Username = x.User.GetUsername(),
            }).ToListAsync();
            return response;
        }

        public async Task<CollectionResponse.GetList> GetListAsync()
        {
            CollectionResponse.GetList response = new();
            response.CollectionList = await _collections.Select(x => new CollectionDTO.List
            {
                Id = x.Id,
                Name = x.Name,
            }).ToListAsync();

            return response;
        }
    }
}
