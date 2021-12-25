using FluentValidation;
using System;


namespace Hooop.Shared.Categories
{
    public static class CategoryDTO
    {
        public class Index
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string FeatureImage { get; set; }
        }

        public class List
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }

        public class Detail : Index
        {
            public string Description { get; set; }
        }
        public class Mutate
        {
            public string Name { get; set; }
            public string FeatureImage { get; set; }
            public string Description { get; set; }

            public class Validator : AbstractValidator<Mutate>
            {
                public Validator()
                {
                    RuleFor(x => x.Name).NotEmpty().Length(1,250);
                    RuleFor(x => x.FeatureImage).NotEmpty().WithMessage("Afbeelding is verplicht.");
                    RuleFor(x => x.Description).NotEmpty().Length(1, 250);
                }
            }
        }

    }
}
