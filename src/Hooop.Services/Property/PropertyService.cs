using Hooop.Persistence;
using Hooop.Shared.Property;
using Microsoft.EntityFrameworkCore;
using System;
using Hooop.Domain.Gallery;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Services.Property
{
    public class PropertyService : IPropertyService
    {
        public PropertyService(ArtworkDbContext dbContext)
        {
            _dbContext = dbContext;
            _properties = dbContext.Properties;
        }

        private readonly ArtworkDbContext _dbContext;
        private readonly DbSet<Hooop.Domain.Gallery.Property> _properties;

        public async Task<PropertyResponse.Create> CreateAsync(PropertyRequest.Create request)
        {
            PropertyResponse.Create response = new();

            var model = request.Property;
            var property = _properties.Add(new Hooop.Domain.Gallery.Property(model.Eigenschap, model.Unit, request.ArtworkId));
          
            await _dbContext.SaveChangesAsync();

            response.PropertyId = property.Entity.Id;
            return response;
        }

        public Task DeleteAsync(PropertyRequest.Delete request)
        {
            throw new NotImplementedException();
        }

        public Task<PropertyResponse.Edit> EditAsync(PropertyRequest.Edit request)
        {
            throw new NotImplementedException();
        }

        public async Task<PropertyResponse.GetIndex> GetIndexAsync(PropertyRequest.GetIndex request)
        {
            PropertyResponse.GetIndex response = new();
            response.Properties = _properties.Where(x => x.ArtworkId == request.ArtworkId).Select(x => new PropertyDTO.Index
            {
                Id = x.Id,
                Eigenschap = x.Eigenschap,
                Unit = x.Unit,
                ArtworkId = x.ArtworkId
            }).ToList();
            return response;
        }
    }
}
