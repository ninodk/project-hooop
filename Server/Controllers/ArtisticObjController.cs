using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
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
        #region Properties
        private readonly IArtisticObjRepository _artisticObjRepository;
        #endregion

        #region Contructors
        public ArtisticObjController(IArtisticObjRepository context)
        {
            _artisticObjRepository = context;
        }
        #endregion

        #region Methods
        // GET: api/artisticObj
        /// <summary>
        /// Get all ArtisticObjects
        /// </summary>
        /// <returns>array of ArtisticObjects</returns>
        [HttpGet]
        public IEnumerable<ArtisticObj> Get()
        {
            return _artisticObjRepository.GetAll();
        }

        // GET: api/artisticObj/5
        /// <summary>
        /// Get the ArtisticObject with given id
        /// </summary>
        /// <param name="id">the id of the artisticObject</param>
        /// <returns>The artisticObject</returns>
        [HttpGet("{id}")]
        public ActionResult<ArtisticObj> GetArtisticObj(int id)
        {
            ArtisticObj arb = _artisticObjRepository.GetBy(id);
            if(arb == null) return NotFound();
            return arb;
        }

        // POST: api/artisticObj
        /// <summary>
        /// Adds a new artisticObj
        /// </summary>
        /// <param name="artisticObj">the new artisticObj</param>
        [HttpPost]
        public ActionResult<ArtisticObj> Post(ArtisticObjDTO bo)
        {

            ArtisticObj arb = new ArtisticObj(bo);
            _artisticObjRepository.Add(arb);
            _artisticObjRepository.SaveChanges();

            return CreatedAtAction(nameof(GetArtisticObj), new { id = arb.Id }, arb);
        }
        // PUT: api/artisticObj/5
        /// <summary>
        /// Modifies a artisticObj
        /// </summary>
        /// <param name="id">id of the artisticObj to be modified</param>
        /// <param name="artisticObj">the modified artisticObj</param>
        [HttpPut( "{id}")]
        public IActionResult Put(int id, ArtisticObjDTO bo)
        {
            ArtisticObj arb = new ArtisticObj(bo);
            if(id != arb.Id)
            {
                return BadRequest();
            }
            _artisticObjRepository.Update(arb);
            _artisticObjRepository.SaveChanges();
            return NoContent();
        }

        // DELETE: api/artisticObj/5
        /// <summary>
        /// Deletes a artisticObj
        /// </summary>
        /// <param name="id">the id of the artisticObj to be deleted</param>
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            ArtisticObj arb = _artisticObjRepository.GetBy(id);
            if(arb == null)
            {
                return NotFound();
            }
            _artisticObjRepository.Delete(arb);
            _artisticObjRepository.SaveChanges();
            return NoContent();
        }


        // POST: api/savefile
        /// <summary>
        /// Save the uploaded file
        /// </summary>
        [Route("SaveFile")]
        [HttpPost]
        public JsonResult SaveFile()
        {
            // work in progress
            return new JsonResult("Not implemented yet");
        }
        #endregion




    }
}

