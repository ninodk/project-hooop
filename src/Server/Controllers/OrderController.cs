using Hooop.Shared.Bid;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Hooop.Shared.Order;

namespace Hooop.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService OrderService;
        public OrderController(IOrderService orderService)
        {
            this.OrderService = orderService;
        }
        [HttpGet]
        public Task<OrderResponse.GetIndex> GetIndexAsync([FromQuery] OrderRequest.GetIndex request)
        {
            return OrderService.GetIndexAsync(request);
        }
        [HttpPost]
        public Task<OrderResponse.Create> CreateAsync([FromBody] OrderRequest.Create request)
        {
            return OrderService.CreateAsync(request);
        }
    }
}
