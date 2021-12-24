using Hooop.Client.Extensions;
using Hooop.Shared.Artwork;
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

        private readonly HttpClient client;
        private const string endpoint = "api/artwork";
        public ArtworkService(HttpClient client)
        {
            this.client = client;
        }

        public async Task<ArtworkResponse.Create> CreateAsync(ArtworkRequest.Create request)
        {
            var response = await client.PostAsJsonAsync(endpoint, request);
            return await response.Content.ReadFromJsonAsync<ArtworkResponse.Create>();
        }

        public Task DeleteAsync(ArtworkRequest.Delete request)
        {
            throw new NotImplementedException();
        }

        public Task<ArtworkResponse.Edit> EditAsync(ArtworkRequest.Edit request)
        {
            throw new NotImplementedException();
        }

        public async Task<ArtworkResponse.GetDetail> GetDetailAsync(ArtworkRequest.GetDetail request)
        {
            var response = await client.GetFromJsonAsync<ArtworkResponse.GetDetail>($"{endpoint}/{request.ArtworkId}");
            return response;
        }

        public async Task<ArtworkResponse.GetIndex> GetIndexAsync(ArtworkRequest.GetIndex request)
        {
            var queryParameters = request.GetQueryString();
            var response = await client.GetFromJsonAsync<ArtworkResponse.GetIndex>($"{endpoint}?{queryParameters}");
            return response;
        }

        public async Task<ArtworkResponse.GetIndex> GetLatestAsync()
        {
            var response = await client.GetFromJsonAsync<ArtworkResponse.GetIndex>($"{endpoint}/latest");
            return response;
        }

        public async Task<ArtworkResponse.GetUitgelicht> GetUitgelichtAsync()
        {
            var response = await client.GetFromJsonAsync<ArtworkResponse.GetUitgelicht>($"{endpoint}/uitgelicht");
            return response;
        }

        public async Task<ArtworkResponse.GetUitgelicht> EditUitgelichtAsync(int artworkId)
        {
            var response = await client.PutAsJsonAsync($"{endpoint}/uitgelicht", artworkId);
            return await response.Content.ReadFromJsonAsync<ArtworkResponse.GetUitgelicht>();
        }
    }
}
