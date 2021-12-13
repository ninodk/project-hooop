using Hooop.Shared.Artwork;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Hooop.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ArtworkController : ControllerBase
    {
        private readonly IArtworkService artworkService;

        public ArtworkController(IArtworkService artworkService)
        {
            this.artworkService = artworkService;
        }

        [HttpGet]
        public Task<ArtworkResponse.GetIndex> GetIndexAsync([FromQuery] ArtworkRequest.GetIndex request)
        {
            return artworkService.GetIndexAsync(request);
        }

        [HttpGet("{ProductId}")]
        public Task<ArtworkResponse.GetDetail> GetDetailAsync([FromRoute] ArtworkRequest.GetDetail request)
        {
            return artworkService.GetDetailAsync(request);
        }

        [HttpDelete("{ProductId}")]
        public Task DeleteAsync([FromRoute] ArtworkRequest.Delete request)
        {
            return artworkService.DeleteAsync(request);
        }

        [HttpPost]
        public Task<ArtworkResponse.Create> CreateAsync([FromBody] ArtworkRequest.Create request)
        {
            return artworkService.CreateAsync(request);
        }

        [HttpPut]
        public Task<ArtworkResponse.Edit> EditAsync([FromBody] ArtworkRequest.Edit request)
        {
            return artworkService.EditAsync(request);
        }
    }
}