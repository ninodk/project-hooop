using FluentValidation;
using Hooop.Shared.Auction;
using Hooop.Shared.Categories;
using Hooop.Shared.Property;
using System;
using System.Collections.Generic;

namespace Hooop.Shared.Artwork
{
    public static class ArtworkDTO
    {
        public class Index
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public double Price { get; set; }
            public string ImageUrl { get; set; }
        }

        public class IndexApp
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public DateTime BeginDatum { get; set; }
            public DateTime EindDatum { get; set; }
            public double Price { get; set; }
            public string ImageUrl { get; set; }
            public string CollectieName { get; set; }
            public string CategoryNaam { get; set; }
        }

            public class Detail : Index
        {
            public AuctionDTO.Detail Auction { get; set; }
            public string Description { get; set; }
            public DateTime BeginDatum { get; set; }
            public DateTime EindDatum { get; set; }
            public string AuctionType { get; set; }
            public string CollectieName { get; set; }
            public int? CollectieId { get; set; }
            public string CategoryNaam { get; set; }
            public int CategoryId { get; set; }
            
        }

        public class Create
        {
            public string Name { get; set; }
            public string Description { get; set; }
            public DateTime Startdatum { get; set; }
            public DateTime Einddatum { get; set; }
            public double prijs { get; set; }
            public int auctionStatus { get; set; }
            public int auctionType { get; set; }
            public int CollectionId { get; set; }
            public int CategoryId { get; set; }
            public int ImageAmount { get; set; }

            public Create()
            {
                Startdatum = DateTime.Now;
                Einddatum = DateTime.Now.AddDays(14);
            }

            public class Validator : AbstractValidator<Create>
            {
                public Validator()
                {
                    RuleFor(x => x.Name)
                        .NotEmpty().WithMessage("De titel van een kunstwerk mag niet leeg zijn.")
                        .Length(1, 30).WithMessage("De titel van een kunstwerk moet tussen de 1 en 30 karakters bevatten.");
                    RuleFor(x => x.Description)
                        .NotEmpty().WithMessage("De beschrijving van een kunstwerk mag niet leeg zijn.")
                        .Length(1, 250).WithMessage("De beschrijving van een kunstwerk moet tussen de 1 en 250 karakters bevatten.");
                    RuleFor(x => x.Startdatum)
                        .NotEmpty().WithMessage("De startdatum van een kunstwerk mag niet leeg zijn.")
                        .Must(date => date >= DateTime.Today).WithMessage("De startdatum mag niet in het verleden liggen.");
                    RuleFor(x => x.prijs)
                        .NotEmpty().WithMessage("De prijs van een kunstwerk mag niet leeg zijn.")
                        .Must(prijs => prijs > 0).WithMessage("De prijs van een kunstwerk mag niet 0 of negatief zijn.");
                    RuleFor(x => x.Einddatum)
                        .NotEmpty().WithMessage("De einddatum van een veiling mag niet leeg zijn.")
                        .GreaterThan(x => x.Startdatum).WithMessage("De einddatum van een veiling moet na de begindatum van een veiling vallen.");
                    RuleFor(x => x.CategoryId)
                        .NotEmpty().WithMessage("Gelieve een categorie te kiezen");
                    RuleFor(x => x.ImageAmount).GreaterThanOrEqualTo(1)
                        .WithMessage("Gelieve een foto toe te voegen.");
                }
            }
        }

        public class Mutate
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public double Price { get; set; }
            public string Description { get; set; }
            public DateTime BeginDatum { get; set; }
            public DateTime EindDatum { get; set; }
            public string AuctionType { get; set; }
            public int AuctionId { get; set; }
            public string CollectieName { get; set; }
            public int AuctionStatus { get; set; }

        }
    }
}
