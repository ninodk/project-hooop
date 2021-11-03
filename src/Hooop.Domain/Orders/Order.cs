using Ardalis.GuardClauses;
using Hooop.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Orders
{
    public class Order : Entity
    {
        public List<OrderLine> _orderlines = new List<OrderLine>();
        public IReadOnlyList<OrderLine> Items => _orderlines.AsReadOnly();

        public DeliveryDate DeliveryDate { get; set; }
        public DateTime OrderDate { get; set; }
        public DeliveryOption DeliveryOption { get; set; }
        public Address ShippingAddress { get; set; }

        public Money Total => Items.Sum(orderline => orderline.Item.Price * orderline.Item.Quantity);
        

        public Order(DeliveryDate deliveryDate, DateTime orderDate, DeliveryOption deliveryOption, 
            Address shippingAddress)
        {
            ShippingAddress = Guard.Against.Null(shippingAddress, nameof(shippingAddress));
            OrderDate = DateTime.UtcNow;
            DeliveryDate = deliveryDate;

        }
    }
}
