using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Users
{
    public class Artist : User
    {
        public IList<string> PersonalLinks = new List<string>();
        public string Bio { get; set; }
        public bool Verified { get; set; }

        public Artist() : base()
        {

        }
    }
}
