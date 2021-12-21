using Hooop.Domain.Auctions;
using Hooop.Domain.Common;
using Hooop.Domain.Gallery;
using Hooop.Domain.Users;
using Hooop.Persistence;
using Hooop.Shared.Bid;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Threading.Tasks;
using Hooop.Domain.Events;

namespace Hooop.Services.Bid
{
    public class BidService : IBidService
    {
        public BidService(ArtworkDbContext dbContext)
        {
            _dbContext = dbContext;
            _artworks = dbContext.Artworks;
            _bids = dbContext.Bids;
        }

        private readonly ArtworkDbContext _dbContext;
        private readonly DbSet<Artwork> _artworks;
        private readonly DbSet<Domain.Events.Bid> _bids;

        public async Task<BidResponse.GetIndex> GetIndexAsync(BidRequest.GetIndex request)
        {
            BidResponse.GetIndex response = new();
            var query = _bids.AsQueryable();
            query = query.Where(x => x.Artwork.Id.Equals(request.ArtworkId));
            query = query.OrderByDescending(x => x.Date);

            response.Bids = await query.Select(x => new BidDTO.Index
            {
                Id = x.Id,
                Datum = x.Date,
                Amount = (double)x.Amount.Value
            }).ToListAsync();
            return response;
        }

        public async Task<BidResponse.Create> CreateAsync(BidRequest.Create request)
        {
            BidResponse.Create response = new();

            var model = request.Bid;

            var auction = new Auction(new Money((decimal)model.Artwork.Price), AuctionType.TimedAuction, AuctionStatus.Active, model.Artwork.BeginDatum, model.Artwork.EindDatum);
            var user = new Administrator(
                new Username("Matheus", "Oliveira"),
                new Address("Affligem", "Langestraat 123", "1790", "Vlaams-Brabant", "Belgium"),
                "matheus.oliveira@hooopgallery.com",
                "+32412345678",
                new DateTime(1998, 3, 10),
                UserStatus.Active
                );
            var amount = new Money((decimal)model.Amount);
            var type = (EventType)model.EventType;

            var artwork = await _artworks.SingleOrDefaultAsync(a => a.Id == request.Bid.Artwork.Id);

            var newBid = _bids.Add(new Domain.Events.Bid(type, user, artwork, amount, auction));

            await _dbContext.SaveChangesAsync();

            response.Id = newBid.Entity.Id;
            return response;
        }

        //private IQueryable<Domain.Events.Bid> GetBidById(int bidId) => _bids.AsNoTracking().Where(p => p.Id == bidId);
    }
}