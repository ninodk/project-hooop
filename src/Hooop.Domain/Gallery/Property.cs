using Ardalis.GuardClauses;
using Hooop.Domain.Common;

namespace Hooop.Domain.Gallery
{
    public class Property : Entity
    {
        public string Eigenschap { get; set; }
        public string Unit { get; set; }
        public int ArtworkId { get; set; }
        //public List<Artwork> Artworks { get; set; }


        public Property(string eigenschap, string unit, int artworkId)
        {
            Eigenschap = Guard.Against.Null(eigenschap, nameof(eigenschap));
            Unit = Guard.Against.Null(unit, nameof(unit));
            ArtworkId = artworkId;
        }
    }
}
