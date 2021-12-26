using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Categories
{
    public static class CategoryResponse
    {
        public class GetIndex
        {
            public List<CategoryDTO.Index> Categories { get; set; }
        }
        public class GetDetail
        {
            public CategoryDTO.Detail Category { get; set; }
        }
        public class Create
        {
            public int CategoryId { get; set; }
            public Uri UploadUri { get; set; }
        }
        public class GetList
        {
            public List<CategoryDTO.List> CategoryList { get; set; }
        }
        public class Edit
        {
            public int CategoryId { get; set; }
            public Uri UploadUri { get; set; }
        }
        public class Delete {}

    }
}
