using FluentValidation;
using Hooop.Domain.Users;
using Hooop.Shared.Artwork;
using Hooop.Shared.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Collections
{
    public static class CollectionDTO
    {
        public class Index
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public string LogoImage { get; set; }
            public string FeatureImage { get; set; }
            public string BannerImage { get; set; }
            public string Username { get; set; }
        }
        public class Detail : Index
        {
            
            public string ExternalLink { get; set; }
            //public List<ArtworkDTO.Index> Artworks { get; set; } 

        }

        public class List
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }

        public class Create
        {
            public string Name { get; set; }
            public string Description { get; set; }
            public string ExternalLink { get; set; }
            public string LogoImage { get; set; }
            public string FeatureImage { get; set; }
            public string BannerImage { get; set; }
            public UserDTO.Index User { get; set; }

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
