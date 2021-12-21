using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Property
{
    public static class PropertyResponse
    {
        public class GetIndex
        {
            public List<PropertyDTO.Index> Properties { get; set; }
        }

        public class Create
        {
            public int PropertyId { get; set; }
        }
        public class GetList
        {
            public List<PropertyDTO.List> PropertyList { get; set; }
        }
        public class Edit
        {
            public int PropertyId { get; set; }
        }
        public class Delete { }
    }
}
