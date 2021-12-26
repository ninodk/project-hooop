using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Artwork
{
    public static class ArtworkRequest
    {
        public class GetIndex
        {
            public int ArtworkId { get; set; }
            public string SearchName { get; set; }
            public string Status { get; set; }
            public string Category { get; set; }
            public int? Collection { get; set; }
            public decimal? MinimumPrice { get; set; }
            public decimal? MaximumPrice { get; set; }
            public int Page { get; set; }
            public int Amount { get; set; } = 20;

        }

        public class GetDetail
        {
            public int ArtworkId { get; set; }
        }

        public class Delete
        {
            public int ArtworkId { get; set; }
        }

        public class Create
        {
            public ArtworkDTO.Create Artwork { get; set; }
        }





        public class Edit
        {
            public int ArtworkId { get; set; }
            public ArtworkDTO.Mutate Artwork { get; set; }
        }
    }
}