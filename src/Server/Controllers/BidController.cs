using Hooop.Shared.Bid;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
namespace Hooop.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BidController : ControllerBase
    {
        private readonly IBidService bidService;

        public BidController(IBidService bidService)
        {
            this.bidService = bidService;
        }

        [HttpGet]
        public Task<BidResponse.GetIndex> GetIndexAsync([FromQuery] BidRequest.GetIndex request)
        {
            return bidService.GetIndexAsync(request);
        }

        [HttpPost]
        [Authorize(Roles = "Administrator,Artist,Buyer")]
        public Task<BidResponse.Create> CreateAsync([FromBody] BidRequest.Create request)
        {
            return bidService.CreateAsync(request);
        }
    }
}