using Hooop.Client.Infrastructure;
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
        private readonly HttpClient authenticatedClient;
        private readonly PublicClient publicClient;
        private const string endpoint = "api/collection";
        public CollectionService(HttpClient authenticatedClient, PublicClient publicClient)
        {
            this.authenticatedClient = authenticatedClient;
            this.publicClient = publicClient;
        }

        public async Task<CollectionResponse.Create> CreateAsync(CollectionRequest.Create request)
        {
            var response = await authenticatedClient.PostAsJsonAsync(endpoint, request);
            return await response.Content.ReadFromJsonAsync<CollectionResponse.Create>();
        }

        public async Task DeleteAsync(CollectionRequest.Delete request)
        {
            await authenticatedClient.DeleteAsync($"{endpoint}/{request.CollectionId}");
        }

        public async Task<CollectionResponse.Edit> EditAsync(CollectionRequest.Edit request)
        {
            var response = await authenticatedClient.PutAsJsonAsync($"{endpoint}", request);
            return await response.Content.ReadFromJsonAsync<CollectionResponse.Edit>();
        }

        public async Task<CollectionResponse.GetDetail> GetDetailAsync(CollectionRequest.GetDetail request)
        {
            var response = await publicClient.Client.GetFromJsonAsync<CollectionResponse.GetDetail>($"{endpoint}/{request.CollectionId}");
            return response;
        }

        public async Task<CollectionResponse.GetIndex> GetIndexAsync(CollectionRequest.GetIndex request)
        {
            var response = await publicClient.Client.GetFromJsonAsync<CollectionResponse.GetIndex>($"{endpoint}");
            return response;
        }

        public async Task<CollectionResponse.GetList> GetListAsync()
        {
            var response = await publicClient.Client.GetFromJsonAsync<CollectionResponse.GetList>($"{endpoint}/list");
            return response;
        }
        /*
        public async Task<CollectionResponse.Edit> EditLogoImgAsync(CollectionRequest.Edit request)
        {
            Console.WriteLine("Testje ---------");
            var response = await authenticatedClient.PutAsJsonAsync(endpoint, request);
            return await response.Content.ReadFromJsonAsync<CollectionResponse.Edit>();
        }

        public async Task<CollectionResponse.Edit> EditFeatureImgAsync(CollectionRequest.Edit request)
        {
            var response = await authenticatedClient.PutAsJsonAsync(endpoint, request);
            return await response.Content.ReadFromJsonAsync<CollectionResponse.Edit>();
        }

        public async Task<CollectionResponse.Edit> EditBannerImgAsync(CollectionRequest.Edit request)
        {
            var response = await authenticatedClient.PutAsJsonAsync(endpoint, request);
            return await response.Content.ReadFromJsonAsync<CollectionResponse.Edit>();
        }
        */
    }
}
