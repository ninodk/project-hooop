using Hooop.Domain.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.User
{
    public static class UserDTO
    {
        public class Index
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }
        public class Detail : Index
        {

        }
    }
}
