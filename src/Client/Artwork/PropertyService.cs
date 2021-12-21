using Hooop.Shared.Property;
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
        private readonly HttpClient client;
        private const string endpoint = "api/property";
        public PropertyService(HttpClient client)
        {
            this.client = client;
        }

        public async Task<PropertyResponse.Create> CreateAsync(PropertyRequest.Create request)
        {
            var response = await client.PostAsJsonAsync(endpoint, request);
            return await response.Content.ReadFromJsonAsync<PropertyResponse.Create>();
        }

        public Task DeleteAsync(PropertyRequest.Delete request)
        {
            throw new NotImplementedException();
        }

        public Task<PropertyResponse.Edit> EditAsync(PropertyRequest.Edit request)
        {
            throw new NotImplementedException();
        }

        public async Task<PropertyResponse.GetIndex> GetIndexAsync(PropertyRequest.GetIndex request)
        {
            var response = await client.GetFromJsonAsync<PropertyResponse.GetIndex>($"{endpoint}/{request.ArtworkId}");
            return response;
        }
    }
}
