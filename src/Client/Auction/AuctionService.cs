using Hooop.Client.Extensions;
using Hooop.Client.Infrastructure;
using Hooop.Shared.Auction;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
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
        private readonly HttpClient authenticatedClient;
        private readonly PublicClient publicClient;
        private const string endpoint = "api/auction";
        public AuctionService(HttpClient authenticatedClient, PublicClient publicClient)
        {
            this.authenticatedClient = authenticatedClient;
            this.publicClient = publicClient;
        }
        public async Task<AuctionResponse.GetIndex> GetIndexAsync(AuctionRequest.GetIndex request)
        {
            var queryParameters = request.GetQueryString();
            var response = await publicClient.Client.GetFromJsonAsync<AuctionResponse.GetIndex>($"{endpoint}?{queryParameters}");
            return response;
        }
        public async Task<AuctionResponse.GetDetail> GetDetailAsync(AuctionRequest.GetDetail request)
        {
            try
            {
                var response = await authenticatedClient.GetFromJsonAsync<AuctionResponse.GetDetail>($"{endpoint}/{request.AuctionId}");
                return response;
            }
            catch (AccessTokenNotAvailableException ex)
            {
                ex.Redirect();
                throw;
            }
        }
        public async Task<AuctionResponse.Edit> EditAsync(AuctionRequest.Edit request)
        {
            try
            {
                var response = await authenticatedClient.PutAsJsonAsync(endpoint, request);
                return await response.Content.ReadFromJsonAsync<AuctionResponse.Edit>();
            }
            catch (AccessTokenNotAvailableException ex)
            {
                ex.Redirect();
                throw;
            }
        }
    }
}