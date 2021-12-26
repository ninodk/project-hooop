using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Order
{
    public interface IOrderService
    {
        Task<OrderResponse.GetIndex> GetIndexAsync(OrderRequest.GetIndex request);
        Task<OrderResponse.GetDetail> GetDetailAsync(OrderRequest.GetDetail request);
        Task<OrderResponse.Create> CreateAsync(OrderRequest.Create request);
        public void SendPurchaseEmail(string email, string origin, int artworkId, string artworkName);
        public void SendAdminPurchaseEmail(string email, string origin, int artworkId, string artworkName, string userName);

    }
}