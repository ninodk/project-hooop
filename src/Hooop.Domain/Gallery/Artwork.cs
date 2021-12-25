using Ardalis.GuardClauses;
using Hooop.Domain.Auctions;
using Hooop.Domain.Common;
using Hooop.Domain.Events;
using Hooop.Domain.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Gallery
{
    public class Artwork : Entity
    {

        public List<Property> Properties = new ();
       // private readonly List<Event> _events = new();
       // public IReadOnlyList<Event> Events => _events.AsReadOnly();

        public string Name { get; set; }
        public string Description { get; set; }
        public Category Category { get; set; }
        public Auction Auction { get; set; }
        public Marketstatus Marketstatus { get; set; }
        //public User User { get; set; }
        public Collection Collectie { get; set; }
        public string ImageUrl { get; set; }


        private Artwork()
        {

        }
        /*
        public Artwork(string name, string description, Category category, Auction auction, Marketstatus marketstatus, User user)
        {
            Name = Guard.Against.Null(name, nameof(name));
            Description = Guard.Against.Null(description, nameof(description));
            Category = Guard.Against.Null(category, nameof(category));
            Auction = auction;
            Marketstatus = Guard.Against.Null(marketstatus, nameof(marketstatus));
            User = Guard.Against.Null(user, nameof(user));
        }
        */
        public Artwork(string name, string description, int id)
        {
            Name = name;
            Description = description;
            Id = id;
        }

        public Artwork(string name, string description, Category category, Auction auction, Marketstatus marketstatus, Collection collection, string imageUrl)
        {
            Name = name;
            Description = description;
            Category = category;
            Marketstatus = marketstatus;
            Collectie = collection;
            Auction = new Auction(auction.Price, auction.AuctionType, auction.AuctionStatus, auction.StartDate, auction.EndDate, this);
            ImageUrl = imageUrl;
        }
        
        public Artwork(string name, string description, int id, Category category, Auction auction, Marketstatus marketstatus, Collection collection)
        {
            Name = name;
            Description = description;
            Id = id;
            Category = category;
            Marketstatus = marketstatus;
            Collectie = collection;
            Auction = auction;
        }
    }
}
