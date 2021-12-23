using Hooop.Persistence;
using Hooop.Shared.Order;
using Hooop.Shared.Artwork;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hooop.Shared.Auction;
using Hooop.Domain.Common;
using Hooop.Domain.Events.Orders;
using Hooop.Domain.Users;
using Hooop.Domain.Auctions;
using Hooop.Domain.Gallery;

namespace Hooop.Services.Order
{
    public class OrderService : IOrderService
    {
        public OrderService(ArtworkDbContext dbContext)
        {
            _dbContext = dbContext;
            _artworks = dbContext.Artworks;
            _orders = dbContext.Orders;
        }

        private readonly ArtworkDbContext _dbContext;
        private readonly DbSet<Domain.Events.Orders.Order> _orders;
        private readonly DbSet<Artwork> _artworks;

        public async Task<OrderResponse.Create> CreateAsync(OrderRequest.Create request)
        {
            OrderResponse.Create response = new();

            var model = request.Order;

            var artwork = await _artworks.SingleOrDefaultAsync(a => a.Id == request.Order.Artwork.Id);

            //var auction = new Auction(new Money((decimal)model.Artwork.Price), AuctionType.TimedAuction, AuctionStatus.Active, model.Artwork.BeginDatum, model.Artwork.EindDatum);
            var user = new Administrator(
                new Username("Matheus", "Oliveira"),
                new Address("Affligem", "Langestraat 123", "1790", "Vlaams-Brabant", "Belgium"),
                "matheus.oliveira@hooopgallery.com",
                "+32412345678",
                new DateTime(1998, 3, 10),
                UserStatus.Active
                );
            var option = (DeliveryOption)model.DeliveryOption;
            var date = new DeliveryDate(model.DeliveryDate);
            var address = new Address(model.Address.City, model.Address.Street, model.Address.Postalcode, model.Address.Province, model.Address.Country);
            //var item = new 

            var newOrder = _orders.Add(new Domain.Events.Orders.Order(Domain.Events.EventType.Purchased, user, artwork, date, option, address));

            foreach (var o in model.OrderLines)
            {
                var oi = new OrderItem(artwork, o.OrderItem.Quantity);
                var ol = new OrderLine(oi);
                newOrder.Entity.AddOrderline(ol);
            }

            await _dbContext.SaveChangesAsync();


            response.Id = newOrder.Entity.Id;
            return response;
        }

        //ORDERLINES EN TOTAL NIET FUNCTIONEEL
        public async Task<OrderResponse.GetDetail> GetDetailAsync(OrderRequest.GetDetail request)
        {
            OrderResponse.GetDetail response = new();
            response.Order = await GetOrderById(request.Id)
                .Select(x => new OrderDTO.Detail
                {
                    Id = x.Id,
                    DeliveryDate = x.DeliveryDate.Date,
                    DeliveryOption = (int)x.DeliveryOption,
                    OrderLines = (List<OrderLineDTO.Detail>)x.Items.Select(ol => new OrderLineDTO.Detail
                    {
                        Id = ol.Id,
                        OrderItem = new OrderItemDTO.Index
                        {
                            Quantity = ol.Item.Quantity,
                            Artwork = new ArtworkDTO.Detail
                            {
                                Id = ol.Item.Artwork.Id,
                                AuctionType = ol.Item.Artwork.Auction.AuctionType.ToString(),
                                BeginDatum = ol.Item.Artwork.Auction.StartDate,
                                EindDatum = ol.Item.Artwork.Auction.EndDate,
                                Description = ol.Item.Artwork.Description,
                                Name = ol.Item.Artwork.Name,
                                Price = (double)ol.Item.Artwork.Auction.Price.Value,
                                Auction = new AuctionDTO.Detail
                                {
                                    Id = ol.Item.Artwork.Auction.Id,
                                    AuctionStatus = (int)ol.Item.Artwork.Auction.AuctionStatus,
                                    AuctionType = (int)ol.Item.Artwork.Auction.AuctionType,
                                    StartDate = ol.Item.Artwork.Auction.StartDate,
                                    EndDate = ol.Item.Artwork.Auction.EndDate,
                                    Price = (double)ol.Item.Artwork.Auction.Price.Value
                                }
                            }
                        }
                    }),
                    Address = new AddressDTO.Index
                    {
                        City = x.ShippingAddress.City,
                        Street = x.ShippingAddress.Street,
                        Country = x.ShippingAddress.Country,
                        Postalcode = x.ShippingAddress.Postalcode,
                        Province = x.ShippingAddress.Province
                    },
                    Artwork = new ArtworkDTO.Detail
                    {
                        Id = x.Artwork.Id,
                        AuctionType = x.Artwork.Auction.AuctionType.ToString(),
                        BeginDatum = x.Artwork.Auction.StartDate,
                        EindDatum = x.Artwork.Auction.EndDate,
                        Description = x.Artwork.Description,
                        Name = x.Artwork.Name,
                        Price = (double)x.Artwork.Auction.Price.Value,
                        Auction = new AuctionDTO.Detail
                        {
                            Id = x.Artwork.Auction.Id,
                            AuctionStatus = (int)x.Artwork.Auction.AuctionStatus,
                            AuctionType = (int)x.Artwork.Auction.AuctionType,
                            StartDate = x.Artwork.Auction.StartDate,
                            EndDate = x.Artwork.Auction.EndDate,
                            Price = (double)x.Artwork.Auction.Price.Value
                        }
                    },
                    TotalAmount = 0
                    //TotalAmount = (int)x.Total.Value
                }).SingleOrDefaultAsync();

            return response;
        }

        public async Task<OrderResponse.GetIndex> GetIndexAsync(OrderRequest.GetIndex request)
        {
            OrderResponse.GetIndex response = new();
            var query = _orders.AsQueryable();
            query = query.Where(x => x.From.Id.Equals(request.UserId));
            query = query.OrderByDescending(x => x.Date);

            response.Orders = await query.Select(x => new OrderDTO.Index
            {
                Id = x.Id,
                DeliveryDate = x.DeliveryDate.Date,
                TotalAmount = (int)x.Total.Value
            }).ToListAsync();
            return response;
        }

        private IQueryable<Domain.Events.Orders.Order> GetOrderById(int orderId) => _orders.AsNoTracking().Where(p => p.Id == orderId);
    }
}
