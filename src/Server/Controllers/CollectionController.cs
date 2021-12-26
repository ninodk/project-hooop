using Hooop.Shared.Collections;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Hooop.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CollectionController : ControllerBase
    {
        private readonly ICollectionService collectionService;

        public CollectionController(ICollectionService collectionService)
        {
            this.collectionService = collectionService;
        }

        [HttpGet]
        public Task<CollectionResponse.GetIndex> GetIndexAsync([FromQuery] CollectionRequest.GetIndex request)
        {
            return collectionService.GetIndexAsync(request);
        }

        [HttpGet("{CollectionId}")]
        public Task<CollectionResponse.GetDetail> GetDetailAsync([FromRoute] CollectionRequest.GetDetail request)
        {
            return collectionService.GetDetailAsync(request);
        }

        [HttpDelete("{CollectionId}")]
        [Authorize(Roles = "Administrator,Artist")]
        public Task DeleteAsync([FromRoute] CollectionRequest.Delete request)
        {
            return collectionService.DeleteAsync(request);
        }

        [HttpPost]
        [Authorize(Roles="Administrator,Artist")]
        public Task<CollectionResponse.Create> CreateAsync([FromBody] CollectionRequest.Create request)
        {
            return collectionService.CreateAsync(request);
        }

        [HttpPut]
        [Authorize(Roles = "Administrator,Artist")]
        public Task<CollectionResponse.Edit> EditAsync([FromBody] CollectionRequest.Edit request)
        {
            Console.WriteLine("testjeeeeuh");
            return collectionService.EditAsync(request);
        }

        [HttpGet("list")]
        public Task<CollectionResponse.GetList> GetListAsync()
        {
            return collectionService.GetListAsync();
        }
    }
}