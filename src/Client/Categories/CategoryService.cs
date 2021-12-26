using Hooop.Client.Infrastructure;
using Hooop.Shared.Categories;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Hooop.Client.Categories
{
    public class CategoryService : ICategoryService
    {
        private readonly HttpClient authenticatedClient;
        private readonly PublicClient publicClient;
        private const string endpoint = "api/admin";
        public CategoryService(HttpClient authenticatedClient, PublicClient publicClient)
        {
            this.authenticatedClient = authenticatedClient;
            this.publicClient = publicClient;
        }

        public async Task<CategoryResponse.Create> CreateAsync(CategoryRequest.Create request)
        {
            try
            {
                var response = await authenticatedClient.PostAsJsonAsync(endpoint, request);
                return await response.Content.ReadFromJsonAsync<CategoryResponse.Create>();
            }
            catch (AccessTokenNotAvailableException ex)
            {
                ex.Redirect();
                throw;
            }
        }

        public Task DeleteAsync(CategoryRequest.Delete request)
        {

            //authenticatedClient
            throw new NotImplementedException();
        }

        public async Task<CategoryResponse.Edit> EditAsync(CategoryRequest.Edit request)
        {
            try
            {
                var response = await authenticatedClient.PutAsJsonAsync($"{endpoint}", request);
                return await response.Content.ReadFromJsonAsync<CategoryResponse.Edit>();
            }
            catch (AccessTokenNotAvailableException ex)
            {
                ex.Redirect();
                throw;
            }
        }

        public async Task<CategoryResponse.GetDetail> GetDetailAsync(CategoryRequest.GetDetail request)
        {
            var response = await publicClient.Client.GetFromJsonAsync<CategoryResponse.GetDetail>($"{endpoint}/{request.CategoryId}");
            return response;
        }

        public async Task<CategoryResponse.GetIndex> GetIndexAsync(CategoryRequest.GetIndex request)
        {
            var response = await publicClient.Client.GetFromJsonAsync<CategoryResponse.GetIndex>($"{endpoint}");
            return response;
        }

        public async Task<CategoryResponse.GetList> GetListAsync()
        {
            var response = await publicClient.Client.GetFromJsonAsync<CategoryResponse.GetList>($"{endpoint}/list");
            return response;
        }

        public async Task<CategoryResponse.Edit> EditImageAsync(CategoryRequest.Edit request)
        {
            var response = await authenticatedClient.PutAsJsonAsync($"{endpoint}", request);
            return await response.Content.ReadFromJsonAsync<CategoryResponse.Edit>();
        }
    }
}
