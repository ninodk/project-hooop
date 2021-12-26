
using Hooop.Domain.Common;
using Hooop.Domain.Gallery;
using Hooop.Domain.Users;
using Hooop.Shared.Artwork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Hooop.Shared.Collections
{
    public class FakeCollectionService : ICollectionService
    {
        private static readonly List<Collection> collections = new();
        static FakeCollectionService()
        {
            /*
            var artID = 0;
            var artworkFaker = new Faker<ArtworkDTO.Index>("nl")
                .UseSeed(2021)
                .RuleFor(x => x.Id, _ => ++artID)
                .RuleFor(x => x.Name, f => f.Commerce.ProductName() + artID)
                .RuleFor(x => x.Price, f => f.Random.Double());
            var userID = 0;
            var userFaker = new Faker<UserDTO.Index>("nl")
                .UseSeed(2021)
                .RuleFor(x => x.Id, _ => ++userID)
                .RuleFor(x => x.Name, f => f.Internet.UserName());

            var collectionID = 0;
            var collectionFaker = new Faker<CollectionDTO.Detail>("nl")
                .UseSeed(2021)
                .RuleFor(c => c.Id, _ => ++collectionID)
                .RuleFor(c => c.Name, f => f.Commerce.ProductName())
                .RuleFor(c => c.Description, f => f.Commerce.ProductDescription())
                .RuleFor(c => c.BannerImage, f => f.Image.Abstract())
                .RuleFor(c => c.FeatureImage, f => f.Internet.Avatar())
                .RuleFor(c => c.ExternalLink, f => f.Internet.Url())
                .RuleFor(c => c.User, f => userFaker.Generate());

            collections = collectionFaker.Generate(8);
            */
            var collectionFaker = new CollectionFaker();
            collections = collectionFaker.Generate(3);

        }
        public async Task<CollectionResponse.GetIndex> GetIndexAsync(CollectionRequest.GetIndex request)
        {
            await Task.Delay(100);
            CollectionResponse.GetIndex response = new();
            response.Collections = collections.Select(x => new CollectionDTO.Index
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                LogoImage = x.LogoImage,
                FeatureImage = x.FeatureImage,
                BannerImage = x.BannerImage,
                Username = x.User.GetUsername(),
            }).ToList();
            return response;
        }
        public async Task<CollectionResponse.GetDetail> GetDetailAsync(CollectionRequest.GetDetail request)
        {
            await Task.Delay(100);
            CollectionResponse.GetDetail response = new();
            response.Collection = collections.Select(x => new CollectionDTO.Detail
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                LogoImage = x.LogoImage,
                FeatureImage = x.FeatureImage,
                BannerImage = x.BannerImage,
                ExternalLink = x.ExternalLink,
                Username = x.User.GetUsername(),
            }).SingleOrDefault(x => x.Id == request.CollectionId);
            return response;
        }

        public async Task<CollectionResponse.Create> CreateAsync(CollectionRequest.Create request)
        {
            await Task.Delay(100);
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
            var collection = new Collection(model.Name, model.Description, model.LogoImage, model.FeatureImage, model.BannerImage, model.ExternalLink, user)
            {
                Id = collections.Max(x => x.Id) + 1
            };
            collections.Add(collection);
            response.CollectionId = collection.Id;
            return response;
        }

        public async Task<CollectionResponse.GetList> GetListAsync()
        {
            await Task.Delay(100);
            CollectionResponse.GetList response = new();
            response.CollectionList = collections.Select(x => new CollectionDTO.List
            {
                Id = x.Id,
                Name = x.Name,
            }).ToList();

            return response;
        }
        public async Task<CollectionResponse.Edit> EditAsync(CollectionRequest.Edit request)
        {
            await Task.Delay(100);
            CollectionResponse.Edit response = new();
            var collection = collections.SingleOrDefault(x => x.Id == request.CollectionId);
            var model = request.Collection;

            collection.Name = model.Name;
            collection.Description = model.Description;
            collection.ExternalLink = model.ExternalLink;
            collection.LogoImage = model.LogoImage;
            collection.FeatureImage = model.FeatureImage;
            collection.BannerImage = model.BannerImage;
            //collection.User = model.User;
            response.CollectionId = collection.Id;
            return response;

        }
        public async Task DeleteAsync(CollectionRequest.Delete request)
        {
            await Task.Delay(100);
            var c = collections.SingleOrDefault(x => x.Id == request.CollectionId);
            collections.Remove(c);
        }

        public Task<CollectionResponse.Edit> EditLogoImgAsync(CollectionRequest.Edit request)
        {
            throw new NotImplementedException();
        }

        public Task<CollectionResponse.Edit> EditFeatureImgAsync(CollectionRequest.Edit request)
        {
            throw new NotImplementedException();
        }

        public Task<CollectionResponse.Edit> EditBannerImgAsync(CollectionRequest.Edit request)
        {
            throw new NotImplementedException();
        }


        /*
public Task<CollectionDTO.Detail> GetDetailAsync(int collectionID)
{
   return Task.FromResult(_collections.Single(x => x.Id == collectionID));
}



public Task<IEnumerable<CollectionDTO.Index>> GetIndexAsync()
{
   return Task.FromResult(_collections.Select(x => new CollectionDTO.Index
   {
       Id = x.Id,
       Name = x.Name,
       Description = x.Description,
       FeatureImage = x.FeatureImage,
       BannerImage = x.BannerImage,
   }));
}
*/


    }
}
