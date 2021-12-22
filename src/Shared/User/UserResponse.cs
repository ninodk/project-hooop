using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.User
{
    public static class UserResponse
    {
        public class GetIndex
        {
            public List<UserDTO.Index> Users { get; set; } = new();
        }
        public class Create
        {
            public string Auth0UserId { get; set; }
        }
    }
}
