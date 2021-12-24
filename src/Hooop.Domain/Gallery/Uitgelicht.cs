using Hooop.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Gallery
{
    public class Uitgelicht : Entity
    {
        public int ArtworkId { get; set; }

        private Uitgelicht()
        {

        }

        public Uitgelicht(int artworkId)
        {
            ArtworkId = artworkId;
        }
    }
}
