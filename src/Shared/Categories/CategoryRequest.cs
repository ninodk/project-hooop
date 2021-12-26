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
            public CategoryDTO.Mutate Category { get; set; }
        }
        public class Edit
        {
            public int CategoryId { get; set; }
            public CategoryDTO.Mutate Category { get; set; }
            public Boolean ImageChanged { get; set; }
        }
        public class Delete
        {
            public int CategoryId { get; set; }
        }

    }
}
