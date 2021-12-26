using Hooop.Client.Extensions;
using Hooop.Client.Infrastructure;
using Hooop.Shared.Artwork;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Hooop.Client.Artwork
{
    public class ArtworkService : IArtworkService
    {

        private readonly HttpClient authenticatedClient;
        private readonly PublicClient publicClient;
        private const string endpoint = "api/artwork";
        public ArtworkService(HttpClient authenticatedClient, PublicClient publicClient)
        {
            this.authenticatedClient = authenticatedClient;
            this.publicClient = publicClient;
        }

        public async Task<ArtworkResponse.Create> CreateAsync(ArtworkRequest.Create request)
        {
            try
            {
                var response = await authenticatedClient.PostAsJsonAsync(endpoint, request);
                return await response.Content.ReadFromJsonAsync<ArtworkResponse.Create>();
            }
            catch (AccessTokenNotAvailableException ex)
            {
                ex.Redirect();
                throw;
            }
        }

        public Task DeleteAsync(ArtworkRequest.Delete request)
        {
            throw new NotImplementedException();
        }

        public async Task<ArtworkResponse.Edit> EditAsync(ArtworkRequest.Edit request)
        {
            try
            {
                var response = await authenticatedClient.PutAsJsonAsync(endpoint, request);
                return await response.Content.ReadFromJsonAsync<ArtworkResponse.Edit>();
            }
            catch (AccessTokenNotAvailableException ex)
            {
                ex.Redirect();
                throw;
            }
        }
        public async Task<ArtworkResponse.GetDetail> GetDetailAsync(ArtworkRequest.GetDetail request)
        {
            var response = await publicClient.Client.GetFromJsonAsync<ArtworkResponse.GetDetail>($"{endpoint}/{request.ArtworkId}");
            return response;
        }
        public async Task<ArtworkResponse.GetIndex> GetIndexAsync(ArtworkRequest.GetIndex request)
        {
            var queryParameters = request.GetQueryString();
            var response = await publicClient.Client.GetFromJsonAsync<ArtworkResponse.GetIndex>($"{endpoint}?{queryParameters}");
            return response;
        }
        public async Task<ArtworkResponse.GetIndex> GetLatestAsync()
        {
            var response = await publicClient.Client.GetFromJsonAsync<ArtworkResponse.GetIndex>($"{endpoint}/latest");
            return response;
        }

        public async Task<ArtworkResponse.GetUitgelicht> GetUitgelichtAsync()
        {
            var response = await publicClient.Client.GetFromJsonAsync<ArtworkResponse.GetUitgelicht>($"{endpoint}/uitgelicht");
            return response;
        }

        public async Task<ArtworkResponse.GetUitgelicht> EditUitgelichtAsync(int artworkId)
        {
            try
            {
                var response = await authenticatedClient.PutAsJsonAsync($"{endpoint}/uitgelicht", artworkId);
                return await response.Content.ReadFromJsonAsync<ArtworkResponse.GetUitgelicht>();
            }
            catch (AccessTokenNotAvailableException ex)
            {
                ex.Redirect();
                throw;
            }
            
        }

        public List<ArtworkDTO.IndexApp> GetIndexAppAsync()
        {
            throw new NotImplementedException();
        }

        public void SendPurchaseEmail(string email, string origin)
        {
            throw new NotImplementedException();
        }

        public void SendRegisteredArtworkEmail(string email, string origin, int artworkId, string artworkName)
        {
            throw new NotImplementedException();
        }

        public void SendeditedArtworkEmail(string email, string origin, int artworkId, string artworkName)
        {
            throw new NotImplementedException();
        }

        public async Task<ArtworkResponse.GetIndex> GetIndexByCategoryAsync(int id)
        {
            var response = await publicClient.Client.GetFromJsonAsync<ArtworkResponse.GetIndex>($"{endpoint}/category/{id}");
            return response;
        }

        public async Task<ArtworkResponse.GetIndex> GetIndexByCollectieAsync(int id)
        {
            var response = await publicClient.Client.GetFromJsonAsync<ArtworkResponse.GetIndex>($"{endpoint}/collectie/{id}");
            return response;
        }
    }
}
