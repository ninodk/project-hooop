using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Order
{
    public static class OrderResponse
    {
        public class GetIndex
        {
            public List<OrderDTO.Index> Orders { get; set; } = new();
        }

        public class GetDetail
        {
            public OrderDTO.Detail Order { get; set; }
        }

        public class Create
        {
            public int Id { get; set; }
        }

    }
}