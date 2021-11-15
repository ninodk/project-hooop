using Ardalis.GuardClauses;
using Hooop.Domain.Common;
using Hooop.Domain.Gallery;
using Hooop.Domain.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Users
{
    public class User : Entity
    {
        public List<Artwork> Artworks = new();
        public List<Collection> Collections = new();
        private readonly List<Order> _orders = new();
        public IReadOnlyList<Order> Orders => _orders.AsReadOnly();

        public Username Name { get; private set; }
        public Address Address { get; set; }
        public string Email { get; set; }
        public string Phonenumber { get; set; }
        public DateTime DateOfBirth { get; set; }
        public UserStatus UserStatus { get; set; }

        public User(Username name, Address address, string email, string phonenumber, DateTime dateOfBirth, UserStatus userStatus)
        {
            Name = Guard.Against.Null(name, nameof(name));
            Address = Guard.Against.Null(address, nameof(address));
            Email = Guard.Against.Null(email, nameof(email));
            Phonenumber = Guard.Against.Null(phonenumber, nameof(phonenumber));
            DateOfBirth = Guard.Against.Null(dateOfBirth, nameof(dateOfBirth));
            UserStatus = Guard.Against.Null(userStatus, nameof(userStatus));
        }
        public Order PlaceOrder(OrderType orderType, DeliveryDate deliveryDate, DeliveryOption deliveryOption, Address shippingAddress)
        {
            var order = new Order(orderType,deliveryDate, deliveryOption, shippingAddress);
            _orders.Add(order);
            return order;

        }
    }
}
