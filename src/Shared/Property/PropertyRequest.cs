using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Property
{
    public static class PropertyRequest
    {
        public class GetIndex
        {
            public string Name { get; set; }
            public string Unit { get; set; }
            public int ArtworkId { get; set; }
        }
       
        public class Create
        {
            public PropertyDTO.Create Property { get; set; }
            public int ArtworkId { get; set; }
        }
        public class GetList
        {
            public int ArtworkId { get; set; }
            public string Name { get; set; }
            public string Unit { get; set; }
        }
        public class Edit
        {
            public int ArtworkId { get; set; }
            public PropertyDTO.Create Property { get; set; }
        }
        public class Delete
        {
            public int PropertyId { get; set; }
        }
    }
}
