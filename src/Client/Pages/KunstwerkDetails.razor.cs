using Append.Blazor.Sidepanel;
using Hooop.Client.Ordering;
using Microsoft.AspNetCore.Components;
using Hooop.Shared.Artwork;
using Hooop.Shared.Bid;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;

namespace Hooop.Client.Pages
{
    public partial class KunstwerkDetails 
    {

        [Inject] public Cart Cart { get; set; }
        [Inject] public ISidepanelService Sidepanel { get; set; }
        [Inject] public IArtworkService ArtworkService { get; set; }
        [Inject] public IBidService BidService { get; set; }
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

        public ArtworkDTO.Detail artwork;
        [Parameter] public int id { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        private List<BidDTO.Index> bids;

        private bool isBuying;
        private bool isBidding;

        protected override async Task OnInitializedAsync()
        {
            ArtworkRequest.GetDetail request = new() { ArtworkId = id };
            var response = await ArtworkService.GetDetailAsync(request);
            artwork = response.Artwork;

            BidRequest.GetIndex requestBids = new() { ArtworkId = id };
            var responseBids = await BidService.GetIndexAsync(requestBids);
            bids = responseBids.Bids;
        }

        private BidDTO.Create bod = new();

        private void koopNuClicked()
        {

        }

        private async void bodClicked()
        {
            bod.Artwork = artwork;
            bod.Auction = artwork.Auction;
            bod.EventType = 0;
            BidRequest.Create request = new()
            {
                Bid = bod
            };

            var response = await BidService.CreateAsync(request);


            var model = new ArtworkDTO.Mutate
            {
                Price = bod.Amount
            };

            ArtworkRequest.Edit requestArt = new()
            {
                ArtworkId = artwork.Id,
                Artwork = model

            };
            var responseArt = await ArtworkService.EditAsync(requestArt);
            NavigationManager.NavigateTo("/Kunstwerken");
            //NavigationManager.NavigateTo("/Kunstwerken/" + response.Id);
        }

        private void Bidding()
        {
            isBidding = true;
        }

        private void CancelBidding()
        {
            isBidding = false;
        }

        private void Buying()
        {
            isBuying = true;
        }

        private void CancelBuying()
        {
            isBuying = false;
        }
    }
}