using Hooop.Shared.Auction;
using Hooop.Shared.Categories;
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
            public int Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
        }

        public class Detail : Index
        {
            public CategoryDTO.Index Category { get; set; }
            public AuctionDTO Auction { get; set; }
        }
    }
}
