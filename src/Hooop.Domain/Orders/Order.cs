using Ardalis.GuardClauses;
using Hooop.Domain.Auctions;
using Hooop.Domain.Common;
using Hooop.Domain.Gallery;
using Hooop.Domain.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Orders
{
    public class Order : Event
    {
        public List<OrderLine> _orderlines = new();
        public IReadOnlyList<OrderLine> Items => _orderlines.AsReadOnly();

        //public OrderType OrderType { get; set; }
        public DeliveryDate DeliveryDate { get; set; }
        //public DateTime OrderDate { get; set; }
        public DeliveryOption DeliveryOption { get; set; }
        public Address ShippingAddress { get; set; }

        public Money Total => Items.Sum(orderline => orderline.Item.Price * orderline.Item.Quantity);
        

        public Order(EventType eventType, User from, Artwork artwork, Money amount,
            DeliveryDate deliveryDate, DeliveryOption deliveryOption, Address shippingAddress) 
            : base(eventType, from, artwork, amount)
        {
            ShippingAddress = Guard.Against.Null(shippingAddress, nameof(shippingAddress));
            DeliveryDate = deliveryDate;
            DeliveryOption = deliveryOption;

        }
        
    }
}
