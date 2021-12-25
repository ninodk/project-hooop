using Hooop.Persistence;
using Hooop.Domain.Gallery;
using Hooop.Shared.Auction;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hooop.Domain.Common;

namespace Hooop.Services.Auction
{
    public class AuctionService : IAuctionService
    {
        public AuctionService(ArtworkDbContext dbContext)
        {
            _dbContext = dbContext;
            _auctions = dbContext.Auctions;
            _bids = dbContext.Bids;
        }

        private readonly ArtworkDbContext _dbContext;
        private readonly DbSet<Domain.Auctions.Auction> _auctions;
        private readonly DbSet<Domain.Events.Bid> _bids;

        public async Task<AuctionResponse.GetDetail> GetDetailAsync(AuctionRequest.GetDetail request)
        {
            AuctionResponse.GetDetail response = new();
            response.Auction = await GetAuctionById(request.AuctionId)
                .Select(x => new AuctionDTO.Detail
                {
                    Id = x.Id,
                    Price = (double)x.Price.Value,
                    StartDate = x.StartDate,
                    EndDate = x.EndDate,
                    AuctionStatus = (int)x.AuctionStatus,
                    AuctionType = (int)x.AuctionType
                })
                .SingleOrDefaultAsync();
            return response;
        }

        public async Task<AuctionResponse.GetIndex> GetIndexAsync(AuctionRequest.GetIndex request)
        {
            AuctionResponse.GetIndex response = new();
            var query = _auctions.AsQueryable();
            query = query.Where(x => x.Id.Equals(request.AuctionId));
            query = query.OrderByDescending(x => x.StartDate);

            response.Auctions = await query.Select(x => new AuctionDTO.Index
            {
                Id = x.Id
            }).ToListAsync();
            return response;
        }

        public async Task<AuctionResponse.Edit> EditAsync(AuctionRequest.Edit request)
        {
            AuctionResponse.Edit response = new();
            var auction = await GetAuctionById(request.AuctionId)
                //.Select(x => new Domain.Auctions.Auction(x.Id, x.Price, x.AuctionType, x.AuctionStatus, x.StartDate, x.EndDate, x.Artwork))
                .SingleOrDefaultAsync();
            var bid = await _bids.SingleOrDefaultAsync(b => b.Id == request.Auction.NewBidId);

            if (bid is not null)
            {
                auction.Price = new Money((decimal)request.Auction.Price);
                //auction.AuctionStatus = (AuctionStatus)request.Auction.AuctionStatus;
                auction.AddBid(bid);

                _auctions.Update(auction);
                //_dbContext.Entry(auction).State = EntityState.Modified;
                await _dbContext.SaveChangesAsync();
                response.AuctionId = auction.Id;
            }

            return response;
        }

        private IQueryable<Domain.Auctions.Auction> GetAuctionById(int auctionId) => _auctions.AsNoTracking().Where(a => a.Id == auctionId);
    }
}
