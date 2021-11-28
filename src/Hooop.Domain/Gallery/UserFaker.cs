using Bogus;
using Hooop.Domain.Common;
using Hooop.Domain.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Gallery
{
    public class UserFaker : Faker<User>
    {
        public UserFaker()
        {
            CustomInstantiator(u => new User(
                new Username(u.Person.FirstName, u.Person.LastName),
                new Address(u.Person.Address.City, u.Person.Address.Street, u.Person.Address.ZipCode, u.Person.Address.State, u.Person.Address.State),
                u.Person.Email,
                u.Person.Phone,
                u.Person.DateOfBirth,
                UserStatus.Active
                ));
            RuleFor(u => u.Id, u => u.Random.Int());
            UseSeed(1337);
        }
    }
}
