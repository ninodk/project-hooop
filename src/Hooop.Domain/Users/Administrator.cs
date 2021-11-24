using Hooop.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Users
{
    public class Administrator : User
    {
        public Administrator(Username name, Address address, string email, string phonenumber, DateTime dateOfBirth, UserStatus userStatus)
            : base(name, address, email, phonenumber, dateOfBirth, userStatus)
        {

        }
    }
}
