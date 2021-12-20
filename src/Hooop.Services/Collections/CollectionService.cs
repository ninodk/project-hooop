using Hooop.Domain.Common;
using Hooop.Domain.Gallery;
using Hooop.Domain.Users;
using Hooop.Persistence;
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

        public CollectionService(ArtworkDbContext dbContext)
        {
            _dbContext = dbContext;
            _collections = dbContext.Collections;
        }

        private readonly ArtworkDbContext _dbContext;
        private readonly DbSet<Collection> _collections;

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

            var collection = _collections.Add(new Collection(model.Name, model.Description, model.LogoImage, model.FeatureImage, model.BannerImage, model.ExternalLink, user));

            await _dbContext.SaveChangesAsync();

            response.CollectionId = collection.Entity.Id;
            return response;
        }

        public Task DeleteAsync(CollectionRequest.Delete request)
        {
            throw new NotImplementedException();
        }

        public Task<CollectionResponse.Edit> EditAsync(CollectionRequest.Edit request)
        {
            throw new NotImplementedException();
        }

        public Task<CollectionResponse.GetDetail> GetDetailAsync(CollectionRequest.GetDetail request)
        {
            throw new NotImplementedException();
        }

        public Task<CollectionResponse.GetIndex> GetIndexAsync(CollectionRequest.GetIndex request)
        {
            throw new NotImplementedException();
        }

        public async Task<CollectionResponse.GetList> GetListAsync()
        {
            CollectionResponse.GetList response = new();
            response.CollectionList = _collections.Select(x => new CollectionDTO.List
            {
                Id = x.Id,
                Name = x.Name,
            }).ToList();

            return response;
        }
    }
}
