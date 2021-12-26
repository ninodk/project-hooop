using Hooop.Client.Extensions;
using Hooop.Client.Infrastructure;
using Hooop.Shared.Bid;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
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
        private readonly HttpClient authenticatedClient;
        private readonly PublicClient publicClient;
        private const string endpoint = "api/bid";

        public BidService(HttpClient authenticatedClient, PublicClient publicClient)
        {
            this.authenticatedClient = authenticatedClient;
            this.publicClient = publicClient;
        }

        public async Task<BidResponse.Create> CreateAsync(BidRequest.Create request)
        {
            try
            {
                var response = await authenticatedClient.PostAsJsonAsync(endpoint, request);
                return await response.Content.ReadFromJsonAsync<BidResponse.Create>();
            }
            catch (AccessTokenNotAvailableException ex)
            {
                ex.Redirect();
                throw;
            }
        }

        public async Task<BidResponse.GetIndex> GetIndexAsync(BidRequest.GetIndex request)
        {
            var queryParameters = request.GetQueryString();
            var response = await publicClient.Client.GetFromJsonAsync<BidResponse.GetIndex>($"{endpoint}?{queryParameters}");
            return response;
        }
    }
}