using Hooop.Domain.Common;
using Hooop.Domain.Gallery;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Users
{
    public class User
    {
        public List<Artwork> Artworks = new();
        public List<Collection> Collections = new();

        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Email { get; set; }
        public string Phonenumber { get; set; }
        public DateTime DateOfBirth { get; set; }
        public Address Address { get; set; }

        public User()
        {

        }

    }
}
