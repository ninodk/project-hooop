using Hooop.Shared.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Artwork
{
    public static class ArtworkResponse
    {
        public class GetIndex
        {
            public List<ArtworkDTO.Index> Artworks { get; set; } = new();
            public int TotalAmount { get; set; }
        }


        public class Create
        {
            public int Id { get; set; }
        }

        public class GetDetail
        {
            public ArtworkDTO.Detail Artwork { get; set; }
        }
    }
}
