using Hooop.Shared.Artwork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hooop.Domain.Auctions;
using Hooop.Domain.Common;
using Hooop.Domain.Gallery;
using Hooop.Domain.Users;
using Hooop.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Hooop.Services
{
    public class ArtworkService : IArtworkService
    {

        private readonly ArtworkDbContext _dbContext;
        private readonly DbSet<Artwork> _artworks;

        public ArtworkService(ArtworkDbContext dbContext)
        {
            _dbContext = dbContext;
            _artworks = dbContext.Artwork;
        }

        public async Task<ArtworkResponse.Create> CreateAsync(ArtworkRequest.Create request)
        {
            ArtworkResponse.Create response = new();
            Money prijs = new Money((decimal)request.Artwork.prijs);
            AuctionStatus auctionStatus = AuctionStatus.Active;
            var type = (AuctionType)request.Artwork.auctionType;

            Auction auction = new Auction(prijs, type, auctionStatus, request.Artwork.Startdatum, request.Artwork.Einddatum);
            var user = new Administrator(
            new Username("Nino", "De Kerpel"),
            new Address("Affligem", "Kerkweg 23", "1790", "Vlaams-Brabant", "Belgium"),
            "nino.dekerpel@hooopgallery.com",
            "+32492983964",
            new DateTime(2000, 5, 3),
            UserStatus.Active
            );
            Collection collection = new Collection(request.Artwork.Collection.Name, request.Artwork.Collection.Description, request.Artwork.Collection.LogoImage, request.Artwork.Collection.FeatureImage, request.Artwork.Collection.BannerImage, request.Artwork.Collection.ExternalLink, user)
            {
                Id = request.Artwork.Collection.Id
            };

            var artwork = new Artwork(request.Artwork.Name, request.Artwork.Description, new Category("test", "test", "test"), auction, Marketstatus.Listed, collection);

            _artworks.Add(artwork);
            // await _dbContext.Set<Artwork>().AddAsync(artwork);
            await _dbContext.SaveChangesAsync();
            response.ArtworkId = artwork.Id;
            return response;

        }

        public async Task DeleteAsync(ArtworkRequest.Delete request)
        {
            //_artworks.RemoveIf(p => p.Id == request.ArtworkId);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<ArtworkResponse.Edit> EditAsync(ArtworkRequest.Edit request)
        {
            ArtworkResponse.Edit response = new();
            var artwork = await GetArtworkById(request.ArtworkId).SingleOrDefaultAsync();

            if(artwork is not null)
            {
                var model = request.Artwork;



                // hier moet er nog vanalles gebeuren

                _dbContext.Entry(artwork).State = EntityState.Modified;
                await _dbContext.SaveChangesAsync();
                response.ArtworkId = artwork.Id;
            }

            return response;
        }

        public async Task<ArtworkResponse.GetDetail> GetDetailAsync(ArtworkRequest.GetDetail request)
        {
            ArtworkResponse.GetDetail response = new();
            response.Artwork = await GetArtworkById(request.ArtworkId)
                .Select(x => new ArtworkDTO.Detail
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description,
                })
                .SingleOrDefaultAsync();
            return response;
        }

        

        public async Task<ArtworkResponse.GetIndex> GetIndexAsync(ArtworkRequest.GetIndex request)
        {
            ArtworkResponse.GetIndex response = new();
            var query = _artworks.AsQueryable().AsNoTracking();

            if(!string.IsNullOrWhiteSpace(request.SearchName))
                query = query.Where(x => x.Name.Contains(request.SearchName));

            response.TotalAmount = query.Count();

            query = query.Take(request.Amount);
            query = query.Skip(request.Amount * request.Page);

            query.OrderBy(x => x.Name);
            response.Artworks = await query.Select(x => new ArtworkDTO.Index
            {
                Id = x.Id,
                Name = x.Name

            }).ToListAsync();




            return response;
        }
        private IQueryable<Artwork> GetArtworkById(int artworkId) => _artworks.AsNoTracking().Where(p => p.Id == artworkId);
    }
}
