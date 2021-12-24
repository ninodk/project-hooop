using Hooop.Shared.Artwork;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;

namespace Hooop.Client.Admin.Components
{
    public partial class Uitgelicht
    {
        [Inject] public IArtworkService ArtworkService { get; set; }
        private ArtworkDTO.Index artwork { get; set; }

        protected override async Task OnInitializedAsync()
        {
            var response = await ArtworkService.GetUitgelichtAsync();
            artwork = response.Artworks[0];
        }
    }
}
