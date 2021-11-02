using Hooop.Domain.Auctions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Gallery
{
    public class Artwork
    {
        public IList<Property> Properties = new List<Property>();
        public string Name { get; set; }
        public string Description { get; set; }
        public AuctionStatus AuctionStatus { get; set; }

        public Artwork()
        {

        }
    }
}
