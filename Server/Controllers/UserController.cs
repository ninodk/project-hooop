using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Hooop.Domain;
using Hooop.Domain.Repo;
using Hooop.Shared.DTOs;

namespace Hooop.Server.Controllers
{
    [ApiConventionType(typeof(DefaultApiConventions))]
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        private readonly IUserRepository _userRepository;

        public UserController(IUserRepository context)
        {
            _userRepository = context;
        }

        #region Methods
        // GET: api/user
        /// <summary>
        /// Get all users
        /// </summary>
        /// <returns>array of Users</returns>
        [HttpGet]
        public IEnumerable<User> Get()
        {
            return _userRepository.GetAll();
        }

        // GET: api/user/5
        /// <summary>
        /// Get the User with given id
        /// </summary>
        /// <param name="id">the id of the user</param>
        /// <returns>The user</returns>
        [HttpGet("{id}")]
        public ActionResult<User> GetUser(int id)
        {
            User urs = _userRepository.GetBy(id);
            if(urs == null) return NotFound();
            return urs;
        }

        // POST: api/user
        /// <summary>
        /// Adds a new User
        /// </summary>
        /// <param name="user">the new artisticObj</param>
        [HttpPost]
        public ActionResult<User> Post(UserDTO bo)
        {

            User usr = new User(bo);
            _userRepository.Add(usr);
            _userRepository.SaveChanges();

            return CreatedAtAction(nameof(GetUser), new { id = usr.Id }, usr);
        }
        // PUT: api/user/5
        /// <summary>
        /// Modifies a user
        /// </summary>
        /// <param name="id">id of the user to be modified</param>
        /// <param name="user">the modified user</param>
        [HttpPut("{id}")]
        public IActionResult Put(int id, UserDTO bo)
        {
            User usr = new User(bo);
            if(id != usr.Id)
            {
                return BadRequest();
            }
            _userRepository.Update(usr);
            _userRepository.SaveChanges();
            return NoContent();
        }

        // DELETE: api/user/5
        /// <summary>
        /// Deletes a user
        /// </summary>
        /// <param name="id">the id of the user to be deleted</param>
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            User usr = _userRepository.GetBy(id);
            if(usr == null)
            {
                return NotFound();
            }
            _userRepository.Delete(usr);
            _userRepository.SaveChanges();
            return NoContent();
        }
        #endregion




    }
}

