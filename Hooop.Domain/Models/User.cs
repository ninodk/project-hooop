using System.Collections.Generic;
using Hooop.Shared.DTOs;


namespace Hooop.Domain
{
    public class User
    {
        #region Properties
        public int Id { get; set; }

        public int UserId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Phone { get; set; }

        public List<ArtisticObj> ArtisticObjList { get; set; }
        #endregion

        #region Constructors
        public User() { }


        public User(UserDTO user) : this()
        {
            Id = user.Id;
            UserId = user.UserId;
            FirstName = user.FirstName;
            LastName = user.LastName;

        }

        #endregion
    }
}