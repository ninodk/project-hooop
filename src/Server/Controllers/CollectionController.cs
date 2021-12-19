using Hooop.Shared.Collections;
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
    }
}
