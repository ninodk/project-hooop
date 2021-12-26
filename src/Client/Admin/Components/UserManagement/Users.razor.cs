using Hooop.Shared.User;
using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Hooop.Client.Admin.Components.UserManagement
{
    public partial class Users
    {
        [Inject] public IUserService UserService { get; set; }
        private List<UserDTO.Index> users;
        private string role;
        protected override async Task OnInitializedAsync()
        {
            await GetUsersAsync();
        }
        private async Task GetUsersAsync()
        {
            UserRequest.GetIndex request = new();
            var response = await UserService.GetIndexAsync(request);
            users = response.Users;
        }
        /*
        private async Task GetRoleAsync(string userId)
        {
            UserRequest.GetRoleByUserId request = new()
            {
                UserId = userId,
            };
            var response = await UserService.GetRoleAsync(request);
            role = response.Role;

        }
        */
        private void BlockUser()
        {

        }
    }
}
