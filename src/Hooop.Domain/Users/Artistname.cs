using Ardalis.GuardClauses;
using Hooop.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Users
{
    public class Artistname : ValueObject
    {
        public string Name { get; set; }
        public Artistname(string artistname)
        {
            Name = Guard.Against.NullOrEmpty(artistname, nameof(artistname));
        }
        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Name.ToLower();
        }
    }
}
