
using Hooop.Shared.DTOs;

namespace Hooop.Domain
{
    public class ArtisticObj
    {
        #region Properties
        public int Id { get; set; }

        public int ArtisticObjId { get; set; }

        public string Category { get; set; }

        public string Description { get; set; }

        public string PhotoFileName { get; set; }

        #endregion

        #region Constructors
        public ArtisticObj() { }

        public ArtisticObj(ArtisticObjDTO artisticObj) : this()
        {
            Id = artisticObj.Id;
            ArtisticObjId = artisticObj.ArtisticObjId;
            Category = artisticObj.Category;
            Description = artisticObj.Description;
            PhotoFileName = artisticObj.PhotoFileName;
        }
        #endregion
    }
}
