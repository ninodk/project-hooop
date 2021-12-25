using Hooop.Client.Ordering;
using Microsoft.AspNetCore.Components;
using Hooop.Shared.Artwork;
using Hooop.Shared.Bid;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using Hooop.Shared.Property;
using Hooop.Shared.Order;
using Hooop.Shared.Auction;
using Append.Blazor.Sidepanel;

namespace Hooop.Client.Pages
{
    public partial class KunstwerkDetails
    {
        [Inject] public Cart Cart { get; set; }
        [Inject] public ISidepanelService Sidepanel { get; set; }
        [Inject] public IArtworkService ArtworkService { get; set; }
        [Inject] public IPropertyService PropertyService { get; set; }
        [Inject] public IBidService BidService { get; set; }
        [Inject] public IAuctionService AuctionService { get; set; }
        [Inject] public IOrderService OrderService { get; set; }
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
        private BidDTO.Create bod = new();
        private OrderDTO.Create order = new();
        private bool isBuying;
        private bool isBidding;
        public List<PropertyDTO.Index> properties;

        protected override async Task OnInitializedAsync()
        {
            ArtworkRequest.GetDetail request = new() { ArtworkId = id };
            var response = await ArtworkService.GetDetailAsync(request);
            artwork = response.Artwork;

            BidRequest.GetIndex requestBids = new() { ArtworkId = id };
            var responseBids = await BidService.GetIndexAsync(requestBids);
            bids = responseBids.Bids;

            PropertyRequest.GetIndex propRequest = new() { ArtworkId = artwork.Id };
            var propResponse = await PropertyService.GetIndexAsync(propRequest);
            properties = propResponse.Properties;
        }

        private async void koopNuClicked()
        {
            //NavigationManager.NavigateTo("/Winkelwagen");
            //DIT ZOU OP EEN ORDER PAGE MOETEN KOMEN
            order.Address = new AddressDTO.Index
            {
                Street = "Langestraat",
                City = "Affligem",
                Postalcode = "1790",
                Province = "Vlaams-Brabant",
                Country = "België"
            };
            order.DeliveryOption = 0;
            order.DeliveryDate = DateTime.Now.AddDays(14);
            var orderItem = new OrderItemDTO.Index
            {
                Artwork = artwork,
                Quantity = 1
            };
            var orderLine = new OrderLineDTO.Detail
            {
                Id = 1234,
                OrderItem = orderItem
            };
            order.OrderLines = new();
            order.OrderLines.Add(orderLine);
            order.Artwork = artwork;
            OrderRequest.Create request = new()
            {
                Order = order
            };
            var responseOrder = await OrderService.CreateAsync(request);
            var model = new AuctionDTO.Mutate
            {
                Price = artwork.Price,
                //AuctionStatus = 2
            };

            AuctionRequest.Edit requestAuc = new()
            {
                AuctionId = artwork.Auction.Id,
                Auction = model
            };
            var responseArt = await AuctionService.EditAsync(requestAuc);
            NavigationManager.NavigateTo("/Kunstwerken");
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
            var model = new AuctionDTO.Mutate
            {
                Price = bod.Amount,
                NewBidId = response.Id
            };
            AuctionRequest.Edit requestAuc = new()
            {
                AuctionId = artwork.Auction.Id,
                Auction = model
            };
            var responseAuc = await AuctionService.EditAsync(requestAuc);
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