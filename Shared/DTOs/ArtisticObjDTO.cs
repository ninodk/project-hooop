using System.ComponentModel.DataAnnotations;


namespace Hooop.Shared.DTOs
{
    public class ArtisticObjDTO
    {

        #region Properties
        [Required]
        public int Id { get; set; }
        [Required]
        public int ArtisticObjId { get; set; }

        public string Category { get; set; }

        public string Description { get; set; }

        public string PhotoFileName { get; set; }
        #endregion

        #region Contructors
        public ArtisticObjDTO() { }

        public ArtisticObjDTO(ArtisticObj artisticObj) : this()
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
