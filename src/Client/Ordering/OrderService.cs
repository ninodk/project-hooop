using Hooop.Client.Extensions;
using Hooop.Shared.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
namespace Hooop.Client.Ordering
{
    public class OrderService : IOrderService
    {
        private readonly HttpClient client;
        private const string endpoint = "api/order";
        public OrderService(HttpClient client)
        {
            this.client = client;
        }
        public async Task<OrderResponse.Create> CreateAsync(OrderRequest.Create request)
        {
            var response = await client.PostAsJsonAsync(endpoint, request);
            return await response.Content.ReadFromJsonAsync<OrderResponse.Create>();
        }
        public async Task<OrderResponse.GetDetail> GetDetailAsync(OrderRequest.GetDetail request)
        {
            var response = await client.GetFromJsonAsync<OrderResponse.GetDetail>($"{endpoint}/{request.Id}");
            return response;
        }
        public async Task<OrderResponse.GetIndex> GetIndexAsync(OrderRequest.GetIndex request)
        {
            var queryParameters = request.GetQueryString();
            var response = await client.GetFromJsonAsync<OrderResponse.GetIndex>($"{endpoint}?{queryParameters}");
            return response;
        }

        public void SendPurchaseEmail(string email, string origin, int artworkId, string artworkName)
        {
            throw new NotImplementedException();
        }

        public void SendAdminPurchaseEmail(string email, string origin, int artworkId, string artworkName, string userName)
        {
            throw new NotImplementedException();
        }
    }
}