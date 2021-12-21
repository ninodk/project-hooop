using Hooop.Client.Extensions;
using Hooop.Shared.Bid;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Hooop.Client.Bid
{
    public class BidService : IBidService
    {
        private readonly HttpClient client;
        private const string endpoint = "api/bid";
        public BidService(HttpClient client)
        {
            this.client = client;
        }

        public async Task<BidResponse.Create> CreateAsync(BidRequest.Create request)
        {
            var response = await client.PostAsJsonAsync(endpoint, request);
            return await response.Content.ReadFromJsonAsync<BidResponse.Create>();
        }

        public async Task<BidResponse.GetIndex> GetIndexAsync(BidRequest.GetIndex request)
        {
            var queryParameters = request.GetQueryString();
            var response = await client.GetFromJsonAsync<BidResponse.GetIndex>($"{endpoint}?{queryParameters}");
            return response;
        }
    }
}
