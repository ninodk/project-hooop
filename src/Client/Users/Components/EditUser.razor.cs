using Hooop.Shared.User;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;

namespace Hooop.Client.Users.Components
{
    public partial class EditUser
    {
        private UserDTO.Mutate user = new();
        [Parameter] public int UserId { get; set; }
        [Parameter] public EventCallback OnUserChanged { get; set; }
        [Inject] public IUserService UserService { get; set; }

        
        protected override async Task OnInitializedAsync()
        {
            
        }
        private async Task EditUserAsync()
        {

        }

    }
}
