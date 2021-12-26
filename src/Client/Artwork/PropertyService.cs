using Hooop.Client.Infrastructure;
using Hooop.Shared.Property;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Hooop.Client.Artwork
{
    public class PropertyService : IPropertyService
    {
        private readonly HttpClient authenticatedClient;
        private readonly PublicClient publicClient;
        private const string endpoint = "api/property";
        public PropertyService(HttpClient client, PublicClient publicClient)
        {
            this.authenticatedClient = client;
            this.publicClient = publicClient;
        }
        public async Task<PropertyResponse.Create> CreateAsync(PropertyRequest.Create request)
        {
            try
            {
                var response = await authenticatedClient.PostAsJsonAsync(endpoint, request);
                return await response.Content.ReadFromJsonAsync<PropertyResponse.Create>();
            }
            catch (AccessTokenNotAvailableException ex)
            {
                ex.Redirect();
                throw;
            }
        }

        public Task DeleteAsync(PropertyRequest.Delete request)
        {
            //authenticatedClient
            throw new NotImplementedException();
        }

        public Task<PropertyResponse.Edit> EditAsync(PropertyRequest.Edit request)
        {
            //authenticatedClient
            throw new NotImplementedException();
        }

        public async Task<PropertyResponse.GetIndex> GetIndexAsync(PropertyRequest.GetIndex request)
        {
            var response = await publicClient.Client.GetFromJsonAsync<PropertyResponse.GetIndex>($"{endpoint}/{request.ArtworkId}");
            return response;
        }
    }
}
