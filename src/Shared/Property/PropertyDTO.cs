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
            public string Eigenschap { get; set; }
            public string Unit { get; set; }
            public int ArtworkId { get; set; }
        }

        public class List
        {
            public string Eigenschap { get; set; }
            public string Unit { get; set; }
        }

        public class Create
        {
            public string Eigenschap { get; set; }
            public string Unit { get; set; }
            public int ArtworkId { get; set; }

            public class Validator : AbstractValidator<Create>
            {
                public Validator()
                {
                    RuleFor(y => y.Eigenschap)
                        .NotEmpty().WithMessage("Eigenschap mag niet leeg zijn");
                    RuleFor(y => y.Unit)
                        .NotEmpty().WithMessage("De unit mag niet leeg zijn.");
                }
            }
        }

        
    }
}
