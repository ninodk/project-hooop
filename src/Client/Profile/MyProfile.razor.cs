using Hooop.Shared.User;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using System.Threading.Tasks;

namespace Hooop.Client.Profile
{
    public partial class MyProfile
    {
        [Inject] NavigationManager Navigation { get; set; }
        [Inject] AuthenticationStateProvider AuthState { get; set; }
        public UserDTO.Detail User { get; set; }

        protected override async Task OnInitializedAsync()
        {
            
        }
    }
}
