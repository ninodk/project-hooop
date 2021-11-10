using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bogus;
using Hooop.Domain.Gallery;

namespace Hooop.Shared.Artwork
{
    public class FakeArtworkService : IArtworkService
    {
        private static readonly List<ArtworkDTO.Index> _artworks = new();
        static FakeArtworkService()
        {
            var categoryFaker = new Faker<Category>("nl")
                .UseSeed(2021)
                .RuleFor(x => x.Name, f => f.Commerce.Categories(1).ToString())
                .RuleFor(x => x.Description, f => f.Commerce.ProductDescription())
                .RuleFor(x => x.FeatureImage, f => f.Image.PicsumUrl());

            var artID = 0;
            var artworkFaker = new Faker<ArtworkDTO.Index>("nl")
                .UseSeed(2021)
                .RuleFor(x => x.Name, f =>
                {
                    ++artID;
                    return f.Commerce.ProductName() + artID;
                })
                .RuleFor(x => x.Description, f => f.Commerce.ProductDescription())
                .RuleFor(x => x.Category, f => categoryFaker.Generate());

            _artworks = artworkFaker.Generate(20);
        }

        public Task<IEnumerable<ArtworkDTO.Index>> GetIndexAsync()
        {
            return Task.FromResult(_artworks.Select(x => new ArtworkDTO.Index
            {
                Name = x.Name,
                Description = x.Description,
                Category = x.Category,
                Auction = x.Auction
            }));
        }

        public Task<ArtworkDTO.Index> GetDetailAsync(string artworkName)
        {
            return Task.FromResult(_artworks.Single(x => x.Name == artworkName));
        }
    }
}
