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
            public string Name { get; set; }
            public string Description { get; set; }
        }

        public class Create
        {
            public ArtworkDTO.Create Artwork { get; set; }
        }
    }
}
