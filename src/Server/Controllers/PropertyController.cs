using Hooop.Shared.Property;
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
        public Task<PropertyResponse.Create> CreateProperty([FromBody] PropertyRequest.Create request)
        {
            return propertyService.CreateAsync(request);
        }
    }
}
