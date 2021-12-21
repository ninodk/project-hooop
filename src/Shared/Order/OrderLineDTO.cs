using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Order
{
    public static class OrderLineDTO
    {
        public class Index
        {
            public int Id { get; set; }
        }

        public class Detail : Index
        {
            public OrderItemDTO.Index OrderItem { get; set; }
        }
    }
}