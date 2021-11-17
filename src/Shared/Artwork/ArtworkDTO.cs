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
        public class Index
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
        }

        public class Detail : Index
        {
           // public CategoryDTO.Index Category { get; set; }
           // public AuctionDTO Auction { get; set; }
        }

        public class Create
        {
            public string Name { get; set; }
            public string Description { get; set; }
            public DateTime Startdatum { get; set; }
            public DateTime Einddatum { get; set; }
            public double prijs { get; set; }
            public AuctionStatus auctionStatus { get; set; }
            public AuctionType auctionType { get; set; }
            public int Id { get; internal set; }
            public Object foto { get; set; }
           // public CategoryDTO.Index Category { get; set; }
           // public AuctionDTO Auction { get; set; }

            public class Validator : AbstractValidator<Create>
            {
                public Validator()
                {
                    RuleFor(x => x.Name).NotEmpty().Length(1, 250);
                    RuleFor(x => x.Description).NotEmpty().Length(1, 250);
                }
            }
        }
    }
}
