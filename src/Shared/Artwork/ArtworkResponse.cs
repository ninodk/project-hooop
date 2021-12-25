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
            public List<ArtworkDTO.Index> Artworks { get; set; }
            public int TotalAmount { get; set; }
        }

        public class GetIndexApp
        {
            public List<ArtworkDTO.Index> Artworks { get; set; }
        }

        public class GetUitgelicht
        {
            public ArtworkDTO.Index Artwork { get; set; }
        }

        public class GetDetail
        {
            public ArtworkDTO.Detail Artwork { get; set; }
        }

        public class Delete
        {
        }



        public class Create
        {
            public int ArtworkId { get; set; }
            public Uri UploadUri { get; set; }
        }

        public class Edit
        {
            public int ArtworkId { get; set; }
        }
    }
}