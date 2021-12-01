using Hooop.Shared.Artwork;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Hooop.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArtworkController : ControllerBase
    {
        private readonly IArtworkService artworkService;
        public ArtworkController(IArtworkService artworkService)
        {
            this.artworkService = artworkService;
        }

        [HttpGet]
        public Task<ArtworkResponse.GetIndex> GetIndexAsync(ArtworkRequest.GetIndex request)
        {
            return artworkService.GetIndexAsync(request);
        }
    }
}
