using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Property
{
    public static class PropertyDTO
    {
        public class Index
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Unit { get; set; }
            public int ArtworkId { get; set; }
        }

        public class List
        {
            public string Name { get; set; }
            public string Unit { get; set; }
        }

        public class Create
        {
            public string Name { get; set; }
            public string Unit { get; set; }
            public int ArtworkId { get; set; }
        }

        public class Validator : AbstractValidator<Create>
        {
            public Validator()
            {
                RuleFor(x => x.Name)
                    .Empty().WithMessage("Naam mag niet leeg zijn");
                RuleFor(x => x.Unit)
                    .Empty().WithMessage("De unit mag niet leeg zijn.");
            }
        }
    }
}
