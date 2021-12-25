using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Bid
{
    public static class BidResponse
    {
        public class GetIndex
        {
            public List<BidDTO.Index> Bids { get; set; }
        }

        public class GetDetail
        {
            public BidDTO.Index Bid { get; set; }
        }

        public class Create
        {
            public int Id { get; set; }
        }
    }
}