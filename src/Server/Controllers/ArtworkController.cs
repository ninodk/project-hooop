using Hooop.Domain.Gallery;
using Hooop.Shared.Artwork;
using Hooop.Shared.Property;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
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
        [HttpGet("app")]
        public List<ArtworkDTO.IndexApp> GetIndexAppAsync()
        {
            return artworkService.GetIndexAppAsync();
        }

        [HttpGet("latest")]
        public Task<ArtworkResponse.GetIndex> GetLatestAsync()
        {
            return artworkService.GetLatestAsync();
        }

        [HttpGet("{ArtworkId}")]
        public Task<ArtworkResponse.GetDetail> GetDetailAsync([FromRoute] ArtworkRequest.GetDetail request)
        {
            return artworkService.GetDetailAsync(request);
        }

        [HttpDelete("{ArtworkId}")]
        [Authorize(Roles = "Administrator")]
        public Task DeleteAsync([FromRoute] ArtworkRequest.Delete request)
        {
            return artworkService.DeleteAsync(request);
        }

        [HttpPost]
        [Authorize(Roles = "Administrator,Artist")]
        public Task<ArtworkResponse.Create> CreateAsync([FromBody] ArtworkRequest.Create request)
        {
            return artworkService.CreateAsync(request);
        }

        [HttpPut]
        [Authorize(Roles = "Administrator,Artist")]
        public Task<ArtworkResponse.Edit> EditAsync([FromBody] ArtworkRequest.Edit request)
        {
            return artworkService.EditAsync(request);
        }

        [HttpGet("uitgelicht")]
        public Task<ArtworkResponse.GetUitgelicht> GetUitgelichtAsync()
        {
            return artworkService.GetUitgelichtAsync();
        }

        [HttpPut("uitgelicht")]
        [Authorize(Roles = "Administrator")]
        public Task<ArtworkResponse.GetUitgelicht> EditUitgelichtAsync([FromBody] int artworkId)
        {
            return artworkService.EditUitgelichtAsync(artworkId);
        }

        [HttpGet("category/{categoryId}")]
        public Task<ArtworkResponse.GetIndex> GetIndexByCategoryAsync([FromRoute] int categoryId)
        {
            return artworkService.GetIndexByCategoryAsync(categoryId);
        }

        [HttpGet("collectie/{collectieId}")]
        public Task<ArtworkResponse.GetIndex> GetIndexByCollectieAsync([FromRoute] int collectieId)
        {
            return artworkService.GetIndexByCollectieAsync(collectieId);
        }

    }
}