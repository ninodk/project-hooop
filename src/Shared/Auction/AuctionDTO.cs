using Hooop.Domain.Auctions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Auction
{
    public class AuctionDTO
    {
        public class Index
        {
            public int Id { get; set; }

        }

        public class Detail
        {
            public double prijs { get; set; }
            public string auctionType { get; set; }
            public string auctionStatus { get; set; }
            public DateTime startDatum { get; set; }
            public DateTime eindDatum { get; set; }
        }
    }
}
