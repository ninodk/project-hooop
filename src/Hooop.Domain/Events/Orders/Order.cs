using Ardalis.GuardClauses;
using Hooop.Domain.Common;
using Hooop.Domain.Gallery;
using Hooop.Domain.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Events.Orders
{
    public class Order : Event
    {
        private readonly List<OrderLine> _orderlines = new();
        public IReadOnlyList<OrderLine> Items => _orderlines.AsReadOnly();

        //public OrderType OrderType { get; set; }
        public DeliveryDate DeliveryDate { get; set; }
        //public DateTime OrderDate { get; set; }
        public DeliveryOption DeliveryOption { get; set; }
        public Address ShippingAddress { get; set; }

        public Money Total => Items.Sum(orderline => orderline.Item.Price * orderline.Item.Quantity);

        private Order()
        {

        }

        public Order(EventType eventType, User from, Artwork artwork,
            DeliveryDate deliveryDate, DeliveryOption deliveryOption, Address shippingAddress)
            : base(eventType, from, artwork)
        {
            ShippingAddress = Guard.Against.Null(shippingAddress, nameof(shippingAddress));
            DeliveryDate = deliveryDate;
            DeliveryOption = deliveryOption;

        }

        public void AddOrderline(OrderLine orderLine)
        {
            _orderlines.Add(orderLine);
        }
    }
}
