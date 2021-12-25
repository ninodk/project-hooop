using FluentValidation;
using Hooop.Shared.Artwork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Order
{
    public static class OrderDTO
    {
        public class Index
        {
            public int Id { get; set; }
            public int TotalAmount { get; set; }
            public DateTime DeliveryDate { get; set; }
        }

        public class Detail : Index
        {
            public int DeliveryOption { get; set; }
            public AddressDTO.Index Address { get; set; }
            public List<OrderLineDTO.Detail> OrderLines { get; set; }
            public ArtworkDTO.Detail Artwork { get; set; }
        }

        public class Create
        {
            public DateTime DeliveryDate { get; set; }
            public int DeliveryOption { get; set; }
            public AddressDTO.Index Address { get; set; }
            public List<OrderLineDTO.Detail> OrderLines { get; set; }
            public ArtworkDTO.Detail Artwork { get; set; }

            public Create()
            {

            }

            //public class Validator : AbstractValidator<Create>
            //{
            //    public Validator()
            //    {
            //        RuleFor(x => x.Address).NotEmpty();
            //    }
            //}
        }
    }
}