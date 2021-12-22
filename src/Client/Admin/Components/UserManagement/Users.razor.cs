using Hooop.Shared.User;
using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hooop.Client.Admin.Components.UserManagement
{
    public partial class Users
    {
        [Inject] public IUserService UserService { get; set; }
        private List<UserDTO.Index> users { get; set; }
        //private IEnumerable<UserDTO.Index>? users;
        protected override async Task OnInitializedAsync()
        {
            //users = await Http.GetFromJsonAsync<UserDto.Index[]>("user");
            UserRequest.GetIndex request = new();
            var response = await UserService.GetIndexAsync(request);
            users = response.Users;
        }
        private void BlockUser()
        {

        }
    }
}
