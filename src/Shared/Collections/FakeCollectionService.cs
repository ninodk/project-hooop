using Bogus;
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
            var collectionID = 0;
            var collectionFaker = new Faker<CollectionDTO.Detail>("nl")
                .UseSeed(2021)
                .RuleFor(c => c.Id, _ => ++collectionID)
                .RuleFor(c => c.Name, f => f.Commerce.ProductName())
                .RuleFor(c => c.Description, f => f.Commerce.ProductDescription())
                .RuleFor(c => c.BannerImage, f => f.Image.Abstract())
                .RuleFor(c => c.FeatureImage, f => f.Internet.Avatar())
                .RuleFor(c => c.ExternalLink, f => f.Internet.Url());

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
