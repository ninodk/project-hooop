using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Collections
{
    public static class CollectionResponse
    {
        public class GetIndex
        {
            public List<CollectionDTO.Index> Collections { get; set; }
        }
        public class GetDetail
        {
            public CollectionDTO.Detail Collection { get; set; }
        }
        public class Create
        {
            public int CollectionId { get; set; }
        }
        public class GetList
        {
            public List<CollectionDTO.List> CollectionList { get; set; }
        }
        public class Edit
        {
            public int CollectionId { get; set; }
        }

    }
}
