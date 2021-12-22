using Hooop.Shared.User;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hooop.Client.Admin.Components.Users
{
    public partial class Users
    {
        private IEnumerable<UserDTO.Index>? users;
        protected override async Task OnInitializedAsync()
        {
            //users = await Http.GetFromJsonAsync<UserDto.Index[]>("user");

        }
    }
}
