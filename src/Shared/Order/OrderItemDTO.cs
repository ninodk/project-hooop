using Hooop.Shared.Artwork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Order
{
    public static class OrderItemDTO
    {
        public class Index
        {
            public ArtworkDTO.Detail Artwork { get; set; }
            public int Quantity { get; set; }
        }
    }
}