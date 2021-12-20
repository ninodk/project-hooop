using Microsoft.AspNetCore.Components;

namespace Hooop.Client.Ordering
{
    public partial class ArtworkOrder
    {
        [Inject] public NavigationManager NavigationManager { get; set; }

        private void KoopNu()
        {
            NavigationManager.NavigateTo("Payment");

        }
    }
}
