using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Order
{
    public static class OrderRequest
    {
        public class GetIndex
        {
            public double TotalAmount { get; set; }
            public DateTime DeliveryDate { get; set; }
            public int UserId { get; set; }
        }

        public class GetDetail
        {
            public int Id { get; set; }
        }

        public class Create
        {
            public OrderDTO.Create Order { get; set; }
        }
    }
}