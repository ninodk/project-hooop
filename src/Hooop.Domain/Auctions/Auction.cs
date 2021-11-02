using Hooop.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Auctions
{
    public class Auction
    {
        public AuctionType AuctionType { get; set; }
        public Money Price { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public Auction()
        {

        }

    }
}
