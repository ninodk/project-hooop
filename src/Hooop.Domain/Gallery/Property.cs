using Ardalis.GuardClauses;
using Hooop.Domain.Common;

namespace Hooop.Domain.Gallery
{
    public class Property : Entity
    {
        public string Name { get; set; }
        public string Unit { get; set; }
        public int ArtworkId { get; set; }
        //public List<Artwork> Artworks { get; set; }


        public Property(string name, string unit, int artworkId)
        {
            Name = Guard.Against.Null(name, nameof(name));
            Unit = Guard.Against.Null(unit, nameof(unit));
            ArtworkId = artworkId;
        }
    }
}
