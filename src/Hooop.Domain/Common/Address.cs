using Ardalis.GuardClauses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Common
{
    public class Address : ValueObject
    {
        public string City { get; }
        public string Street { get; }
        public string Postalcode { get; }
        public string Province { get; }
        public string Country { get; }

        private Address()
        {

        }
        public Address(string city, string street, string postalcode, string province, string country)
        {
            City = Guard.Against.NullOrEmpty(city, nameof(city));
            Street = Guard.Against.NullOrEmpty(street, nameof(street));
            Postalcode = Guard.Against.NullOrEmpty(postalcode, nameof(postalcode));
            Province = Guard.Against.NullOrEmpty(province, nameof(province));
            Country = Guard.Against.NullOrEmpty(country, nameof(country));
        }
        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return City.ToLower();
            yield return Country.ToLower();
            yield return Postalcode.ToLower();
            yield return Province.ToLower();
            yield return Country.ToLower();
        }
    }
}
