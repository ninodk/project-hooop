using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Auction
{
    public static class AuctionRequest
    {
        public class GetIndex
        {
            public int AuctionId { get; set; }
        }

        public class GetDetail
        {
            public int AuctionId { get; set; }
            public double Price { get; set; }
            public int AuctionType { get; set; }
            public int AuctionStatus { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            //public int ArtworkId { get; set; }
        }

        public class Edit
        {
            public int AuctionId { get; set; }
            public AuctionDTO.Mutate Auction { get; set; }
        }
    }
}
