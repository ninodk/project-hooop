using System;

namespace Hooop.Shared.Auction
{
    public static class AuctionDTO
    {
        public class Index
        {
            public int Id { get; set; }

        }

        public class Detail : Index
        {
            public double Price { get; set; }
            public int AuctionType { get; set; }
            public int AuctionStatus { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
        }

        public class Mutate
        {
            public double Price { get; set; }
            public int NewBidId { get; set; }
        }
    }
}
