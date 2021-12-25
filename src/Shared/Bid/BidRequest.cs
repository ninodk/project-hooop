﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Bid
{
    public static class BidRequest
    {
        public class GetIndex
        {
            public DateTime Datum { get; set; }
            public double Amount { get; set; }
            public int ArtworkId { get; set; }
        }

        public class GetDetail
        {
            public int Id { get; set; }
        }

        public class Create
        {
            public BidDTO.Create Bid { get; set; }
        }
    }
}