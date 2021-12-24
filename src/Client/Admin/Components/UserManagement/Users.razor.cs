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
        [Inject] HttpClient Http { get; set; }
        //private List<UserDTO.Index> users { get; set; }
        private IEnumerable<UserDTO.Index>? users;
        protected override async Task OnInitializedAsync()
        {
            users = await Http.GetFromJsonAsync<UserDTO.Index[]>("user");
            /*
            UserRequest.GetIndex request = new();
            var response = await UserService.GetIndexAsync(request);
            users = response.Users;
            */
        }
        private void BlockUser()
        {

        }
    }
}
