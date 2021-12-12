using Ardalis.GuardClauses;
using Hooop.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Gallery
{
    public class Property : Entity
    {
        public string Name { get; set; }
        public string Unit { get; set; }
        //public List<Artwork> Artworks { get; set; }


        public Property(string name, string unit)
        {
            Name = Guard.Against.Null(name, nameof(name));
            Unit = Guard.Against.Null(unit, nameof(unit));
        }
    }
}
