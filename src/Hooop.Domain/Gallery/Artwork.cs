using Ardalis.GuardClauses;
using Hooop.Domain.Auctions;
using Hooop.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Gallery
{
    public class Artwork : Entity
    {
        public List<Property> Properties = new ();

        public string Name { get; set; }
        public string Description { get; set; }
        public Category Category { get; set; }
        public Auction Auction { get; set; }

        public Artwork(string name, string description, Category category, Auction auction)
        {
            Name = Guard.Against.Null(name, nameof(name));
            Description = Guard.Against.Null(description, nameof(description));
            Category = Guard.Against.Null(category, nameof(category));
            Auction = auction;
        }
    }
}
