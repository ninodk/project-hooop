using Hooop.Client.Extensions;
using Hooop.Shared.Auction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Hooop.Client.Auction
{
    public class AuctionService : IAuctionService
    {

        private readonly HttpClient client;
        private const string endpoint = "api/auction";
        public AuctionService(HttpClient client)
        {
            this.client = client;
        }

        public async Task<AuctionResponse.GetIndex> GetIndexAsync(AuctionRequest.GetIndex request)
        {
            var queryParameters = request.GetQueryString();
            var response = await client.GetFromJsonAsync<AuctionResponse.GetIndex>($"{endpoint}?{queryParameters}");
            return response;
        }

        public async Task<AuctionResponse.GetDetail> GetDetailAsync(AuctionRequest.GetDetail request)
        {
            var response = await client.GetFromJsonAsync<AuctionResponse.GetDetail>($"{endpoint}/{request.AuctionId}");
            return response;
        }

        public async Task<AuctionResponse.Edit> EditAsync(AuctionRequest.Edit request)
        {
            var response = await client.PutAsJsonAsync(endpoint, request);
            return await response.Content.ReadFromJsonAsync<AuctionResponse.Edit>();
        }
    }
}
