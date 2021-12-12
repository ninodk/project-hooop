using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Categories
{
    public static class CategoryRequest
    {
        public class GetIndex
        {
            public string Name { get; set; }
            public string FeatureImage { get; set; }
        }
        public class GetDetail
        {
            public int CategoryId { get; set; }
        }
        public class Create
        {
            public CategoryDTO.Create Category { get; set; }
        }
    }
}
