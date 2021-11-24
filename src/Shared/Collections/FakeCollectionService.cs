using Bogus;
using Hooop.Shared.Artwork;
using Hooop.Shared.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Collections
{
    public class FakeCollectionService : ICollectionService
    {
        private static readonly List<CollectionDTO.Detail> _collections = new();

        [Obsolete]
        static FakeCollectionService()
        {
            var artID = 0;
            var artworkFaker = new Faker<ArtworkDTO.Index>("nl")
                .UseSeed(2021)
                .RuleFor(x => x.Id, _ => ++artID)
                .RuleFor(x => x.Name, f => f.Commerce.ProductName() + artID)
                .RuleFor(x => x.Description, f => f.Commerce.ProductDescription());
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

            _collections = collectionFaker.Generate(8);
        }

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
    }
}
