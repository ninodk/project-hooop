using FluentValidation;
using Hooop.Shared.Artwork;
using Hooop.Shared.Auction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Bid
{
    public static class BidDTO
    {
        public class Index
        {
            public int Id { get; set; }
            public DateTime Datum { get; set; }
            public double Amount { get; set; }
        }

        public class Create
        {
            public int EventType { get; set; }
            public ArtworkDTO.Detail Artwork { get; set; }
            public double Amount { get; set; }
            public AuctionDTO.Detail Auction { get; set; }

            public Create()
            {

            }

            public class Validator : AbstractValidator<Create>
            {
                public Validator()
                {
                    RuleFor(x => x.Amount)
                        .NotEmpty().WithMessage("Uw bod mag niet leeg zijn.")
                        .GreaterThan(x => x.Auction.Price).WithMessage("Uw bod moet hoger zijn dan het huidige prijs");
                }
            }
        }
    }
}