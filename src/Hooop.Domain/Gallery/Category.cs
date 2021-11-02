using Hooop.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Gallery
{
    public class Category
    {
        public string Naam { get; set; }
        public string Description { get; set; }
        public Image FeatureImage { get; set; }

        public Category()
        {

        }
    }
}
