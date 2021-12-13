using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bogus;
using Hooop.Shared.Categories;
using Hooop.Domain;
using Hooop.Domain.Gallery;
using Hooop.Domain.Auctions;
using Hooop.Domain.Common;
using Hooop.Shared.Collections;
using Hooop.Domain.Users;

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
            var artworkFaker = new Faker<ArtworkDTO.Detail>("nl")
                .UseSeed(2021)
                .RuleFor(x => x.Id, _ => ++artID)
                .RuleFor(x => x.Name, f => f.Commerce.ProductName() + artID)
                .RuleFor(x => x.Description, f => f.Commerce.ProductDescription())
                .RuleFor(x => x.Category, f => categoryFaker.Generate());

            _artworks = artworkFaker.Generate(20);
        
            */
        }

        public async Task<ArtworkResponse.GetIndex> GetIndexAsync(ArtworkRequest.GetIndex request)
        {
            await Task.Delay(100);
            ArtworkResponse.GetIndex response = new();

            var query = _artworks.AsQueryable();
            if(!string.IsNullOrWhiteSpace(request.SearchName))
                query = query.Where(x => x.Name.Contains(request.SearchName, StringComparison.OrdinalIgnoreCase));

            switch(request.Status)
            {
                case "Active":
                    query = query.Where(x => x.Auction.AuctionStatus.Equals(AuctionStatus.Active));
                    break;
                case "NotActive":
                    query = query.Where(x => x.Auction.AuctionStatus.Equals(AuctionStatus.NotActive));
                    break;
                case "FixedPrice":
                    query = query.Where(x => x.Auction.AuctionType.Equals(AuctionType.FixedPrice));
                    break;
                case "TimedAuction":
                    query = query.Where(x => x.Auction.AuctionType.Equals(AuctionType.TimedAuction));
                    break;
            }

            if(!string.IsNullOrWhiteSpace(request.Category))
                query = query.Where(x => x.Category.Name.Equals(request.Category, StringComparison.OrdinalIgnoreCase));

            //if (!string.IsNullOrWhiteSpace(request.Collection))
            //    query = query.Where(x => x.Collection.Name.Equals(request.Collection, StringComparison.OrdinalIgnoreCase));

            if(request.MinimumPrice is not null)
                query = query.Where(x => x.Auction.Price >= request.MinimumPrice);

            if(request.MaximumPrice is not null)
                query = query.Where(x => x.Auction.Price <= request.MaximumPrice);

            response.TotalAmount = query.Count();

            query = query.Skip(request.Amount * request.Page);
            query = query.Take(request.Amount);
            query.OrderByDescending(x => x.Auction.EndDate);

            response.Artworks = query.Select(x => new ArtworkDTO.Index
            {
                Id = x.Id,
                Name = x.Name,
                Price = (double)x.Auction.Price.Value
            }).ToList();

            return response;
        }

        public async Task<ArtworkResponse.GetDetail> GetDetailAsync(ArtworkRequest.GetDetail request)
        {
            await Task.Delay(100);
            ArtworkResponse.GetDetail response = new();
            response.Artwork = _artworks.Select(x => new ArtworkDTO.Detail
            {
                Description = x.Description,
                Id = x.Id,
                Name = x.Name,
                Price = (double)x.Auction.Price.Value,
                BeginDatum = x.Auction.StartDate,
                EindDatum = x.Auction.EndDate,
                AuctionType = x.Auction.AuctionType.ToString(),
                CollectieName = x.Collectie.Name,
                CollectieId = x.Collectie.Id,
            }).SingleOrDefault(x => x.Id == request.ArtworkId);

            return response;
        }

        public async Task<ArtworkResponse.Create> CreateAsync(ArtworkRequest.Create request)
        {
            await Task.Delay(100);
            ArtworkResponse.Create response = new();

            var model = request.Artwork;
            var id = _artworks.Count() + 1;
            Category category = new Category();
            Money prijs = new Money((decimal)model.prijs);
            var type = (AuctionType)model.auctionType;
            AuctionStatus status = AuctionStatus.Active;
            Domain.Auctions.Auction auction = new Domain.Auctions.Auction(prijs, type, status, model.Startdatum, model.Einddatum);

            var user = new Administrator(
                new Username("Nino", "De Kerpel"),
                new Address("Affligem", "Kerkweg 23", "1790", "Vlaams-Brabant", "Belgium"),
                "nino.dekerpel@hooopgallery.com",
                "+32492983964",
                new DateTime(2000, 5, 3),
                UserStatus.Active
                );

            var collectie = model.Collection;
            Collection collection = new Collection(collectie.Name, collectie.Description, collectie.LogoImage, collectie.FeatureImage, collectie.BannerImage, collectie.ExternalLink, user)
            {
                Id = collectie.Id
            };

            var artwork = new Domain.Gallery.Artwork(model.Name, model.Description, category, auction, Marketstatus.Listed, collection)
            {
                Id = _artworks.Count() + 1
            };

            _artworks.Add(artwork);
            response.ArtworkId = artwork.Id;

            return response;
        }

        public async Task DeleteAsync(ArtworkRequest.Delete request)
        {
            throw new NotImplementedException();
        }

        public async Task<ArtworkResponse.Edit> EditAsync(ArtworkRequest.Edit request)
        {
            throw new NotImplementedException();
        }

        /*
        public async Task<Collection> CollectieOphalen (int collectieId)
        {
            await Task.Delay(100);
            var user = new Administrator(
                new Username("Nino", "De Kerpel"),
                new Address("Affligem", "Kerkweg 23", "1790", "Vlaams-Brabant", "Belgium"),
                "nino.dekerpel@hooopgallery.com",
                "+32492983964",
                new DateTime(2000, 5, 3),
                UserStatus.Active
                );


            CollectionRequest.GetDetail request = new()
            {
                CollectionId = collectieId
            };

            var response = await CollectionService.GetDetailAsync(request);

            var collectie2 = response.Collection;

            return new Collection(collectie2.Name, collectie2.Description, collectie2.LogoImage, collectie2.FeatureImage, collectie2.BannerImage, collectie2.ExternalLink, user);
        }
    */
    }

}
