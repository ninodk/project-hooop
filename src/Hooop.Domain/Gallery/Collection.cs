using Ardalis.GuardClauses;
using Hooop.Domain.Common;
using Hooop.Domain.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Gallery
{
    public class Collection : Entity
    {
        public List<Artwork> Artworks = new();
        public string Name { get; set; }
        public string Description { get; set; }
        public string LogoImage { get; set; }
        public string FeatureImage { get; set; }
        public string BannerImage { get; set; }
        public string ExternalLink { get; set; }
        public User User { get; set; }

        private Collection()
        {

        }
        public Collection(string name, string description, string logoImage, string featureImage, string bannerImage, string externalLink, User user)
        {
            Name = Guard.Against.Null(name, nameof(name));
            Description = Guard.Against.Null(description, nameof(description));
            LogoImage = logoImage;
            FeatureImage = featureImage;
            BannerImage = bannerImage;
            ExternalLink = externalLink;
            User = user;
        }
        
    }
}
