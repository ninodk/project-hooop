using Hooop.Client.Filter;
using Hooop.Shared.Artwork;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hooop.Client.Admin.Components
{
    public partial class Uitgelicht
    {
        [Inject] public IArtworkService ArtworkService { get; set; }
        private ArtworkDTO.Index artwork { get; set; }
        private readonly KunstwerkFilter filter = new();

        private List<ArtworkDTO.Index> artworks;
        private int totalFilteredAmount;

        protected override async Task OnInitializedAsync()
        {
            var uitgelicht = await ArtworkService.GetUitgelichtAsync();
            artwork = uitgelicht.Artwork;

            filter.OnKunstwerkFilterChanged += FilterKunstwerkenAsync;
            ArtworkRequest.GetIndex request = new();
            var response = await ArtworkService.GetIndexAsync(request);
            artworks = response.Artworks;
            totalFilteredAmount = response.TotalAmount;
        }

        private async void FilterKunstwerkenAsync()
        {
            ArtworkRequest.GetIndex request = new()
            {
                SearchName = filter.SearchName,
                Status = filter.Status,
                Category = filter.Category,
                Collection = filter.Collection,
                MinimumPrice = filter.MinimumPrice,
                MaximumPrice = filter.MaximumPrice,
                Page = filter.Page,
                Amount = filter.Amount
            };
            var response = await ArtworkService.GetIndexAsync(request);
            artworks = response.Artworks;
            totalFilteredAmount = response.TotalAmount;
            StateHasChanged();
        }

        public void Dispose()
        {
            filter.OnKunstwerkFilterChanged -= FilterKunstwerkenAsync;
        }

        private async Task ChangeUitgelicht(int artworkId)
        {
            var response = await ArtworkService.EditUitgelichtAsync(artworkId);
            artwork = response.Artwork;
            Console.WriteLine(artworkId);
        }
    }
}
