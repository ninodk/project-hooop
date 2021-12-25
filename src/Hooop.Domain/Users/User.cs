using Ardalis.GuardClauses;
using Hooop.Domain.Auctions;
using Hooop.Domain.Common;
using Hooop.Domain.Events;
using Hooop.Domain.Gallery;
using Hooop.Domain.Events.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Users
{
    public class User : Entity
    {
        // public List<Artwork> Artworks = new();
        // public List<Collection> Collections = new();
        private readonly List<Event> _events = new();
        public IReadOnlyList<Event> events => _events.AsReadOnly();

        public Username Name { get; private set; }
        public Address Address { get; set; }
        public string Email { get; set; }
        public string Phonenumber { get; set; }
        public DateTime DateOfBirth { get; set; }
        public UserStatus UserStatus { get; set; }
        //public string Role { get; set; }
        private User()
        {

        }
        public User(Username name, Address address, string email, string phonenumber, DateTime dateOfBirth, UserStatus userStatus)
        {
            Name = Guard.Against.Null(name, nameof(name));
            Address = Guard.Against.Null(address, nameof(address));
            Email = Guard.Against.Null(email, nameof(email));
            Phonenumber = Guard.Against.Null(phonenumber, nameof(phonenumber));
            DateOfBirth = Guard.Against.Null(dateOfBirth, nameof(dateOfBirth));
            UserStatus = Guard.Against.Null(userStatus, nameof(userStatus));
            //Role = nameof(User);
        }
        public Event PlaceOrder(EventType eventType, Artwork artwork, DeliveryDate deliveryDate, DeliveryOption deliveryOption, Address shippingAddress)
        {
            var order = new Order(eventType, this, artwork, deliveryDate, deliveryOption, shippingAddress);
           // _events.Add(order);
            return order;
        }
        public Event PlaceBid(Artwork artwork, Money amount, Auction auction)
        {
            var bid = new Bid(EventType.Bid, this, artwork, amount, auction);
            _events.Add(bid);
            return bid;
        }
        public string GetUsername()
        {
            return this.Name.Firstname + ' ' + this.Name.Lastname;
        }

    }
}
