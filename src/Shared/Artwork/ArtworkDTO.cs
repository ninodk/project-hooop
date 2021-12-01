using FluentValidation;
using Hooop.Domain.Auctions;
using Hooop.Domain.Common;
using Hooop.Shared.Auction;
using Hooop.Shared.Categories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Artwork
{
    public static class ArtworkDTO
    {
        public static AuctionDTO Auction;



        public class Index
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public double Price { get; set; }
        }

        public class Detail : Index
        {
           // public CategoryDTO.Index Category { get; set; }
            public AuctionDTO.Detail Auction { get; set; }
            public string Description { get; set; }
            public DateTime BeginDatum { get; set; }
            public DateTime EindDatum { get; set; }
            public string AuctionType { get; set; }
        }

        public class Create
        {
            public string Name { get; set; }
            public string Description { get; set; }
            public DateTime Startdatum { get; set; }
            public DateTime Einddatum { get; set; }
            public double prijs { get; set; }
            public string auctionStatus { get; set; }
            public int auctionType { get; set; }
            public int Id { get; internal set; }
            public Object foto { get; set; }
           // public CategoryDTO Category { get; set; }

            public Create()
            {
                Startdatum = DateTime.Now;
                Einddatum = DateTime.Now.AddDays(14);
            }

            public class Validator : AbstractValidator<Create>
            {
                public Validator()
                {
                    RuleFor(x => x.Name).NotEmpty().Length(1, 250);
                    RuleFor(x => x.Description).NotEmpty().Length(1, 250);
                    RuleFor(x => x.Startdatum).NotEmpty().Must(date => date > DateTime.Now.Date);
                }
            }
        }
    }
}
