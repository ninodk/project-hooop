using Hooop.Shared.User;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;

namespace Hooop.Client.Users
{
    public partial class CreateUser
    {
        public UserDTO.Mutate user = new();
        [Parameter] public EventCallback OnUserCreated { get; set; }
        [Inject] public IUserService UserService { get; set; }

        private async Task CreateUserAsync()
        {
            UserRequest.Create request = new()
            {
                User = user
            };
            await UserService.CreateAsync(request);
            await OnUserCreated.InvokeAsync();
        }
    }
}
