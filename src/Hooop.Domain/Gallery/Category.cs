using Ardalis.GuardClauses;
using Hooop.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Gallery
{
    public class Category : Entity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string FeatureImage { get; set; }

        public Category(string name, string description, string featureImage )
        {
            Name = Guard.Against.Null(name, nameof(name));
            Description = Guard.Against.Null(description, nameof(description));
            FeatureImage = featureImage;
        }

        public Category()
        {

        }
    }
}
