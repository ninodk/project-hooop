using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Hooop.Shared.Artwork;
using Hooop.Client.Filter;

namespace Hooop.Client.Pages
{
    public partial class Kunstwerken : IDisposable
    {
        [Inject] IArtworkService ArtworkService { get; set; }
        private readonly KunstwerkFilter filter = new();

        private List<ArtworkDTO.Index> artworks;
        private int totalFilteredAmount;

        protected override async Task OnInitializedAsync()
        {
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
    }
}