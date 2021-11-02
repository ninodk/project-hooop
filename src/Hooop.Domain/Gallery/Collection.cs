using Hooop.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Gallery
{
    public class Collection
    {
        public IList<Artwork> Artworks = new List<Artwork>();
        public string Name { get; set; }
        public string Description { get; set; }
        public Image FeatureImage { get; set; }
        public Image BannerImage { get; set; }
        public string ExternalLink { get; set; }

        public Collection()
        {

        }
    }
}
