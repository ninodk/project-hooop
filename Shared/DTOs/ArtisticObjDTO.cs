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


        #endregion
    }
}
