using Append.Blazor.Sidepanel;
using Hooop.Client.Ordering;
using Microsoft.AspNetCore.Components;
using Hooop.Shared.Artwork;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using Hooop.Shared.Property;

namespace Hooop.Client.Pages
{
    public partial class KunstwerkDetails 
    {

        [Inject] public Cart Cart { get; set; }
        [Inject] public ISidepanelService Sidepanel { get; set; }
        [Inject] public IArtworkService ArtworkService { get; set; }
        [Inject] public IPropertyService PropertyService { get; set; }
        protected override void OnInitialized()
        {
            Cart.OnCartChanged += StateHasChanged;
        }
        public void Dispose()
        {
            Cart.OnCartChanged -= StateHasChanged;
        }

        private void AddToCart()
        {
            Sidepanel.Open<ArtworkOrder>("Order bevestigen");
            Cart.AddItem(artwork.Id, artwork.Name, artwork.Price);
        }
    }
}
