using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Hooop.Shared.DTOs
{
    public class UserDTO
    {
        #region Properties
        [Required]
        public int Id { get; set; }
        [Required]
        public int UserId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Phone { get; set; }

        public List<ArtisticObjDTO> ArtisticObjList { get; set; }
        #endregion

        #region Contructors
        public UserDTO() { }

        public UserDTO(User user) : this()
        {
            Id = user.Id;
            UserId = user.UserId;
            FirstName = user.FirstName;
            LastName = user.LastName;
            Phone = user.Phone;
        }
        #endregion
    }
}