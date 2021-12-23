using Hooop.Client.Extensions;
using Hooop.Shared.User;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Hooop.Client.Users
{
    public class UserService : IUserService
    {
        private readonly HttpClient authenticatedClient;
        private const string endpoint = "api/user";
        public UserService(HttpClient authenticatedClient)
        {
            this.authenticatedClient = authenticatedClient;
        }
        public async Task<UserResponse.GetIndex> GetIndexAsync(UserRequest.GetIndex request)
        {
            var queryParameters = request.GetQueryString();
            var response = await authenticatedClient.GetFromJsonAsync<UserResponse.GetIndex>($"{endpoint}?{queryParameters}");
            return response;
        }
        public Task<UserResponse.GetDetail> GetDetailAsync(UserRequest.GetDetail request)
        {
            throw new System.NotImplementedException();
        }
        public async Task<UserResponse.Create> CreateAsync(UserRequest.Create request)
        {
            var response = await authenticatedClient.PostAsJsonAsync(endpoint, request);
            return await response.Content.ReadFromJsonAsync<UserResponse.Create>();
        }
        public Task<UserResponse.Edit> EditAsync(UserRequest.Edit request)
        {
            throw new System.NotImplementedException();
        }
        public Task DeleteAsync(UserRequest.Delete request)
        {
            throw new System.NotImplementedException();
        }
    }
}
