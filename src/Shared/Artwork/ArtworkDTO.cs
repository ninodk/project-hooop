using Hooop.Domain.Auctions;
using Hooop.Domain.Gallery;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Artwork
{
    public static class ArtworkDTO
    {
        public class Index
        {
            public string Name { get; set; }
            public string Description { get; set; }
            public Category Category { get; set; }
            public Auction Auction { get; set; }
        }

        public class Detail : Index
        {
            //Latere uitwerking indien nodig
        }
    }
}
