using Bogus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Common
{
    public class AddressFaker : Faker<Address>
    {
        public AddressFaker()
        {
            var a = new Bogus.DataSets.Address();
            CustomInstantiator(f => new Address(a.City(), a.StreetAddress(), a.ZipCode(), a.State(), a.Country()));
        }
    }
}
