using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Auction
{
    public static class AuctionResponse
    {
        public class GetIndex
        {
            public List<AuctionDTO.Index> Auctions { get; set; }
        }

        public class GetDetail
        {
            public AuctionDTO.Detail Auction { get; set; }
        }

        public class Edit
        {
            public int AuctionId { get; set; }
        }
    }
}
