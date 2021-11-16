using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bogus;
using Hooop.Shared.Categories;
using Hooop.Domain;

namespace Hooop.Shared.Artwork
{
    public class FakeArtworkService : IArtworkService
    {
        private static readonly List<Domain.Gallery.Artwork> _artworks = new();
        static FakeArtworkService()
        {
            /*
            var catId = 0;
            var categoryFaker = new Faker<CategoryDTO.Index>("nl")
                .UseSeed(2021)
                .RuleFor(x => x.Id, _ => ++catId)
                .RuleFor(x => x.Name, f => f.Commerce.Categories(1).First())
                .RuleFor(x => x.FeatureImage, f => f.Image.PicsumUrl());

            var artID = 0;
            */
        }
            /*
            var artworkFaker = new Faker<ArtworkDTO.Detail>("nl")
                .UseSeed(2021)
                .RuleFor(x => x.Id, _ => ++artID)
                .RuleFor(x => x.Name, f => f.Commerce.ProductName() + artID)
                .RuleFor(x => x.Description, f => f.Commerce.ProductDescription())
                .RuleFor(x => x.Category, f => categoryFaker.Generate());

            _artworks = artworkFaker.Generate(20);
        }
            */
        public Task<IEnumerable<ArtworkDTO.Index>> GetIndexAsync()
        {
            return Task.FromResult(_artworks.Select(x => new ArtworkDTO.Index
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description
            }));
        }
         /*
        public Task<ArtworkDTO.Detail> GetDetailAsync(int id)
        {
            return Task.FromResult(_artworks.Single(x => x.Id == id));
        }
         */
        public async Task<ArtworkDTO.Create> CreateAsync(ArtworkRequest.Create request)
        {
            await Task.Delay(100);
            ArtworkDTO.Create response = new();

            var model = request.Artwork;
            var id = _artworks.Count() + 1;
            var artwork = new Domain.Gallery.Artwork(model.Name, model.Description, id);

            Console.WriteLine(artwork.Name.ToString());

            _artworks.Add(artwork);
            Console.WriteLine(_artworks.Count());
            response.Id = artwork.Id;

            return response;
        }
    }
}
