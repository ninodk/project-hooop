using Hooop.Shared.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Hooop.Client.Collections
{
    public class CollectionService : ICollectionService
    {
        private readonly HttpClient client;
        private const string endpoint = "api/collection";
        public CollectionService(HttpClient client)
        {
            this.client = client;
        }

        public async Task<CollectionResponse.Create> CreateAsync(CollectionRequest.Create request)
        {
            var response = await client.PostAsJsonAsync(endpoint, request);
            return await response.Content.ReadFromJsonAsync<CollectionResponse.Create>();
        }

        public Task DeleteAsync(CollectionRequest.Delete request)
        {
            throw new NotImplementedException();
        }

        public Task<CollectionResponse.Edit> EditAsync(CollectionRequest.Edit request)
        {
            throw new NotImplementedException();
        }

        public async Task<CollectionResponse.GetDetail> GetDetailAsync(CollectionRequest.GetDetail request)
        {
            var response = await client.GetFromJsonAsync<CollectionResponse.GetDetail>($"{endpoint}/{request.CollectionId}");
            return response;
        }

        public async Task<CollectionResponse.GetIndex> GetIndexAsync(CollectionRequest.GetIndex request)
        {
            var response = await client.GetFromJsonAsync<CollectionResponse.GetIndex>($"{endpoint}");
            return response;
        }

        public async Task<CollectionResponse.GetList> GetListAsync()
        {
            var response = await client.GetFromJsonAsync<CollectionResponse.GetList>($"{endpoint}/list");
            return response;
        }
    }
}
