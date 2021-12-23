using Hooop.Domain.Auctions;
using Hooop.Domain.Common;
using Hooop.Domain.Gallery;
using Hooop.Domain.Users;
using Hooop.Persistence;
using Hooop.Shared.Artwork;
using Hooop.Shared.Auction;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Hooop.Services
{
    public class ArtworkService : IArtworkService
    {
        public ArtworkService(ArtworkDbContext dbContext)
        {
            _dbContext = dbContext;
            _artworks = dbContext.Artworks;
            _categories = dbContext.Categories;
            _collections = dbContext.Collections;
            _bids = dbContext.Bids;
        }

        private readonly ArtworkDbContext _dbContext;
        private readonly DbSet<Artwork> _artworks;
        private readonly DbSet<Category> _categories;
        private readonly DbSet<Collection> _collections;
        private readonly DbSet<Domain.Events.Bid> _bids;

        public async Task<ArtworkResponse.Create> CreateAsync(ArtworkRequest.Create request)
        {
            ArtworkResponse.Create response = new();

            var model = request.Artwork;

            Domain.Auctions.Auction auction = new Domain.Auctions.Auction(new Money((decimal)model.prijs), (AuctionType)model.auctionType, AuctionStatus.Active, model.Startdatum, model.Einddatum);

            var collection = await _collections.SingleOrDefaultAsync(c => c.Id == request.Artwork.CollectionId);
            var category = await _categories.SingleOrDefaultAsync(c => c.Id == request.Artwork.CategoryId);

            var artwork = _artworks.Add(new Artwork(model.Name, model.Description, category, auction, Marketstatus.Listed, collection));

            await _dbContext.SaveChangesAsync();
            response.ArtworkId = artwork.Entity.Id;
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
            var artwork = await GetArtworkById(request.ArtworkId)
                .Select(x => new Artwork(x.Name, x.Description, x.Id, x.Category, x.Auction, x.Marketstatus, x.Collectie))
                .SingleOrDefaultAsync();

            if (artwork is not null)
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
                    Description = x.Description,
                    Id = x.Id,
                    Name = x.Name,
                    Price = (double)x.Auction.Price.Value,
                    BeginDatum = x.Auction.StartDate,
                    EindDatum = x.Auction.EndDate,
                    AuctionType = x.Auction.AuctionType.ToString(),
                    CollectieName = x.Collectie.Name,
                    CollectieId = x.Collectie.Id,
                    CategoryId = x.Category.Id,
                    Auction = new AuctionDTO.Detail
                    {
                        Id = x.Auction.Id,
                        Price = (double)x.Auction.Price.Value,
                        StartDate = x.Auction.StartDate,
                        EndDate = x.Auction.EndDate,
                        AuctionStatus = (int)x.Auction.AuctionStatus,
                        AuctionType = (int)x.Auction.AuctionType
                    }
                })
                .SingleOrDefaultAsync();
            return response;
        }



        public async Task<ArtworkResponse.GetIndex> GetIndexAsync(ArtworkRequest.GetIndex request)
        {
            ArtworkResponse.GetIndex response = new();
            var query = _artworks.AsQueryable().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.SearchName))
                query = query.Where(x => x.Name.Contains(request.SearchName));

            response.TotalAmount = query.Count();

            query = query.Take(request.Amount);
            query = query.Skip(request.Amount * request.Page);

            query.OrderBy(x => x.Name);
            response.Artworks = await query.Select(x => new ArtworkDTO.Index
            {
                Id = x.Id,
                Name = x.Name,
                Price = (double)x.Auction.Price.Value
            }).ToListAsync();




            return response;
        }
        private IQueryable<Artwork> GetArtworkById(int artworkId) => _artworks.AsNoTracking().Where(p => p.Id == artworkId);
    }
}
