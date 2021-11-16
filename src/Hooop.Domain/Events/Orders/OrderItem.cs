using Ardalis.GuardClauses;
using Hooop.Domain.Common;
using Hooop.Domain.Gallery;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Events.Orders
{
    public class OrderItem : ValueObject
    {
        public Artwork Artwork { get; set; }
        public int Quantity { get; set; } //Soms kunnen kunstwerken verkocht worden in meerdere onderdelen
        public Money Price { get; set; }

        public OrderItem(Artwork artwork, int quantity)
        {
            Artwork = Guard.Against.Null(artwork, nameof(artwork));
            Quantity = Guard.Against.Negative(quantity, nameof(quantity));
            Price = Artwork.Auction.Price;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Artwork;
            yield return Quantity;
            yield return Price;
        }
    }
}
