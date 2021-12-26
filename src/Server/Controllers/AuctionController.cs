using Hooop.Shared.Auction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
namespace Hooop.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuctionController : ControllerBase
    {
        private readonly IAuctionService auctionService;

        public AuctionController(IAuctionService auctionService)
        {
            this.auctionService = auctionService;
        }

        [HttpGet]
        public Task<AuctionResponse.GetIndex> GetIndexAsync([FromQuery] AuctionRequest.GetIndex request)
        {
            return auctionService.GetIndexAsync(request);
        }

        [HttpGet("{AuctionId}")]
        [Authorize(Roles = "Administrator,Artist,Buyer")]
        public Task<AuctionResponse.GetDetail> GetDetailAsync([FromRoute] AuctionRequest.GetDetail request)
        {
            return auctionService.GetDetailAsync(request);
        }

        [HttpPut]
        [Authorize(Roles = "Administrator,Artist,Buyer")]
        public Task<AuctionResponse.Edit> EditAsync([FromBody] AuctionRequest.Edit request)
        {
            return auctionService.EditAsync(request);
        }
    }
}