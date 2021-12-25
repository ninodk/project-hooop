using Ardalis.GuardClauses;
using Hooop.Domain.Common;
using Hooop.Domain.Events;
using Hooop.Domain.Gallery;
using Hooop.Domain.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Auctions
{
    public class Auction : Entity
    {
        private readonly List<Bid> _bids = new();
        public IReadOnlyList<Bid> Bids => _bids.AsReadOnly();

        public Money Price { get; set; }
        public Artwork Artwork { get; set; }
        public int ArtworkId { get; set; }
        public AuctionType AuctionType { get; set; }
        /*
         * enum AuctionStatus verdwijnt in de implementatie en wordt vervangen door property Marketstatus bij Artwork
         * Momenteel laat ik het staan om geïmplementeerde code werkend te houden
         */
        public AuctionStatus AuctionStatus { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        private Auction()
        {

        }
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

        public Auction(Money price, AuctionType auctionType, AuctionStatus auctionStatus, DateTime startDate, DateTime endDate, Artwork artwork)
        {
            Price = Guard.Against.Null(price, nameof(price));
            AuctionType = auctionType;
            AuctionStatus = Guard.Against.Null(auctionStatus, nameof(auctionStatus));
            StartDate = startDate;
            EndDate = endDate;
            Artwork = artwork;
        }

        public void AddBid(Bid b)
        {
            _bids.Add(b);
        }
    }
}
