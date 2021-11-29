using Bogus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Users
{
    public class UsernameFaker : Faker<Username>
    {
        public UsernameFaker()
        {
            var a = new Bogus.DataSets.Name();
            CustomInstantiator(u => new Username(u.Person.FirstName, u.Person.LastName));
        }
    }
}
