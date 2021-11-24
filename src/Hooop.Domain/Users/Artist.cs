using Ardalis.GuardClauses;
using Hooop.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Users
{
    public class Artist : User
    {
        public Artistname Artistname { get; set; }
        public IList<string> PersonalLinks = new List<string>();
        public string Bio { get; set; }
        public bool Verified { get; set; }

        public Artist(Username name, Address address, string email, string phonenumber, DateTime dateOfBirth, Artistname artistname, string bio, bool verified, UserStatus userStatus) 
            : base(name, address, email, phonenumber, dateOfBirth, userStatus)
        {
            Artistname = Guard.Against.Null(artistname, nameof(bio));
            Bio = bio;
            Verified = verified;
        }
    }
}
