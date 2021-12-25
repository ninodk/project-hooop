using Hooop.Shared.Categories;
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
        private readonly HttpClient client;
        private const string endpoint = "api/admin";
        public CategoryService(HttpClient client)
        {
            this.client = client;
        }

        public async Task<CategoryResponse.Create> CreateAsync(CategoryRequest.Create request)
        {
            var response = await client.PostAsJsonAsync(endpoint, request);
            return await response.Content.ReadFromJsonAsync<CategoryResponse.Create>();
        }

        public Task DeleteAsync(CategoryRequest.Delete request)
        {
            throw new NotImplementedException();
        }

        public async Task<CategoryResponse.Edit> EditAsync(CategoryRequest.Edit request)
        {
            var response = await client.PutAsJsonAsync($"{endpoint}", request);
            return await response.Content.ReadFromJsonAsync<CategoryResponse.Edit>();
        }

        public async Task<CategoryResponse.GetDetail> GetDetailAsync(CategoryRequest.GetDetail request)
        {
            var response = await client.GetFromJsonAsync<CategoryResponse.GetDetail>($"{endpoint}/{request.CategoryId}");
            return response;
        }

        public async Task<CategoryResponse.GetIndex> GetIndexAsync(CategoryRequest.GetIndex request)
        {
            var response = await client.GetFromJsonAsync<CategoryResponse.GetIndex>($"{endpoint}");
            return response;
        }

        public async Task<CategoryResponse.GetList> GetListAsync()
        {
            var response = await client.GetFromJsonAsync<CategoryResponse.GetList>($"{endpoint}/list");
            return response;
        }

        public async Task<CategoryResponse.Edit> EditImageAsync(CategoryRequest.Edit request)
        {
            var response = await client.PutAsJsonAsync($"{endpoint}", request);
            return await response.Content.ReadFromJsonAsync<CategoryResponse.Edit>();
        }
    }
}
