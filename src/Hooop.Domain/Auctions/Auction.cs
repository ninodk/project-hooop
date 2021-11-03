using Ardalis.GuardClauses;
using Hooop.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Auctions
{
    public class Auction : Entity
    {
        public List<Bid> Bids = new List<Bid>();

        public Money Price { get; set; }
        
        public AuctionType AuctionType { get; set; }
        public AuctionStatus AuctionStatus { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        
        public Auction(Money price, AuctionType auctionType, AuctionStatus auctionStatus, DateTime startDate, DateTime endDate)
        {
            /*
            Price = Guard.Against.Null(price, nameof(price));
            AuctionType = Guard.Against.Null(auctionType, nameof(auctionType));
            StartDate = Guard.Against.Null(startDate, nameof(startDate));
            EndDate = Guard.Against.Null(endDate, nameof(endDate));
            */
            Price = Guard.Against.Null(price, nameof(price));
            AuctionType = auctionType;
            AuctionStatus = Guard.Against.Null(auctionStatus, nameof(auctionStatus));
            StartDate = startDate;
            EndDate = endDate;
        }


    }
}
