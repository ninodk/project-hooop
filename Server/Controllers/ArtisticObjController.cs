using System.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Hooop.Domain;
using Hooop.Shared.DTOs;
using Hooop.Domain.Repo;

namespace Hooop.Server.Controllers
{
    [ApiConventionType(typeof(DefaultApiConventions))]
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class ArtisticObjController : ControllerBase
    {

        private readonly IArtisticObjRepository _artisticObjRepository;

        public ArtisticObjController(IArtisticObjRepository context)
        {
            _artisticObjRepository = context;
        }

        // GET: api/artisticObj
        /// <summary>
        /// Get all ArtisticObjects
        /// </summary>
        /// <returns>array of ArtisticObjects</returns>
        [HttpGet]
        public JsonResult Get()
        {
            return new JsonResult(_artisticObjRepository.GetAll());
        }

        // POST: api/artisticObj
        /// <summary>
        /// Adds a new artisticObj
        /// </summary>
        /// <param name="artisticObj">the new artisticObj</param>
        [HttpPost]
        public JsonResult Post(ArtisticObjDTO bo)
        {

            bo.ArtisticObjId = _artisticObjRepository.GetAll().Count();
            ArtisticObj arb = new ArtisticObj(bo);
            _artisticObjRepository.Add(arb);
            _artisticObjRepository.SaveChanges();
            JsonResult jr = new JsonResult(arb);

            return jr;
        }
        // PUT: api/artisticObj
        /// <summary>
        /// Modifies a artisticObj
        /// </summary>
        /// <param name="artisticObj">the modified artisticObj</param>
        [HttpPut]
        public JsonResult Put(ArtisticObjDTO bo)
        {
            return new JsonResult(artisticObjRepository.EditOne(new ArtisticObj(bo)));
        }

        // DELETE: api/artisticObj/5
        /// <summary>
        /// Deletes a artisticObj
        /// </summary>
        /// <param name="id">the id of the artisticObj to be deleted</param>
        [HttpDelete("{id}")]
        public JsonResult Delete(int id)
        {
            return new JsonResult(artisticObjRepository.DeleteOne(id));
        }


        // POST: api/savefile
        /// <summary>
        /// Save the uploaded file
        /// </summary>
        [Route("SaveFile")]
        [HttpPost]
        public JsonResult SaveFile()
        {
            return new JsonResult(artisticObjRepository.SaveFile(Request));
        }

        // GET: api/artisticObj/5
        /// <summary>
        /// Get the artisticObj with given id
        /// </summary>
        /// <param name="id">the id of the artisticObj</param>
        /// <returns>The artisticObj</returns>
        [HttpGet("{id}")]
        public JsonResult GetArtisticObj(int id)
        {
            return new JsonResult(artisticObjRepository.GetById(id));
        }




    }
}

