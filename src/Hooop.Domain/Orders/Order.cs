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
        public List<OrderLine> _orderlines = new();
        public IReadOnlyList<OrderLine> Items => _orderlines.AsReadOnly();

        public OrderType OrderType { get; set; }
        public DeliveryDate DeliveryDate { get; set; }
        public DateTime OrderDate { get; set; }
        public DeliveryOption DeliveryOption { get; set; }
        public Address ShippingAddress { get; set; }

        public Money Total => Items.Sum(orderline => orderline.Item.Price * orderline.Item.Quantity);
        

        public Order(OrderType orderType, DeliveryDate deliveryDate, DeliveryOption deliveryOption, 
            Address shippingAddress)
        {
            OrderType = Guard.Against.Null(orderType, nameof(orderType));
            ShippingAddress = Guard.Against.Null(shippingAddress, nameof(shippingAddress));
            OrderDate = DateTime.UtcNow;
            DeliveryDate = deliveryDate;
            DeliveryOption = deliveryOption;

        }
        
    }
}
