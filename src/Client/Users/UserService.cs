using Hooop.Client.Extensions;
using Hooop.Client.Infrastructure;
using Hooop.Shared.User;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Hooop.Client.Users
{
    public class UserService : IUserService
    {
        private readonly HttpClient authenticatedClient;
        private readonly PublicClient publicClient;
        private const string endpoint = "api/user";
        public UserService(HttpClient authenticatedClient, PublicClient publicClient)
        {
            this.authenticatedClient = authenticatedClient;
            this.publicClient = publicClient;
        }
        public async Task<UserResponse.GetIndex> GetIndexAsync(UserRequest.GetIndex request)
        {
            var queryParameters = request.GetQueryString();
            var response = await authenticatedClient.GetFromJsonAsync<UserResponse.GetIndex>($"{endpoint}?{queryParameters}");
            return response;
        }
        public Task<UserResponse.GetDetail> GetDetailAsync(UserRequest.GetDetail request)
        {
            //publicClient
            throw new System.NotImplementedException();
        }
        /*
        public async Task<UserResponse.GetRoleByUserId> GetRoleAsync(UserRequest.GetRoleByUserId request)
        {
            var response = await authenticatedClient.GetFromJsonAsync<UserResponse.GetRoleByUserId>($"users/{request.UserId}/roles");
            return response;
        }
        */
        public async Task<UserResponse.Create> CreateAsync(UserRequest.Create request)
        {
            //publicClient?
            var response = await authenticatedClient.PostAsJsonAsync(endpoint, request);
            return await response.Content.ReadFromJsonAsync<UserResponse.Create>();
        }
        public Task<UserResponse.Edit> EditAsync(UserRequest.Edit request)
        {
            //authenticatedClient
            throw new System.NotImplementedException();
        }
        public Task DeleteAsync(UserRequest.Delete request)
        {
            //authenticatedClient
            throw new System.NotImplementedException();
        }
    }
}
