using Hooop.Shared.Artwork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Collections
{
    public static class CollectionDTO
    {
        public class Index
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public string FeatureImage { get; set; }
            public string BannerImage { get; set; }
        }
        public class Detail : Index
        {
            public string ExternalLink { get; set; }
            public List<ArtworkDTO.Index> Artworks { get; set; }

        }
    }
}
