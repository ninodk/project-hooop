using Hooop.Shared.Property;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Hooop.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropertyController : ControllerBase
    {
        private readonly IPropertyService propertyService;

        public PropertyController(IPropertyService propertyService)
        {
            this.propertyService = propertyService;
        }

        [HttpPost]
        [Authorize(Roles = "Administrator,Artist")]
        public Task<PropertyResponse.Create> CreateProperty([FromBody] PropertyRequest.Create request)
        {
            return propertyService.CreateAsync(request);
        }

        [HttpGet("{ArtworkId}")]
        public Task<PropertyResponse.GetIndex> GetIndexAsync([FromRoute] PropertyRequest.GetIndex request)
        {
            return propertyService.GetIndexAsync(request);
        }
    }
}
