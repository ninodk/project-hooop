using Ardalis.GuardClauses;
using Hooop.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Events.Orders
{
    public class OrderLine : Entity
    {

        public OrderItem Item { get; }

        private OrderLine()
        {

        }
        public OrderLine(OrderItem item)
        {
            Item = Guard.Against.Null(item, nameof(OrderItem));
        }
    }
}
