using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Backend_API.Data.Repositories;
using Backend_API.DTOs;
using Backend_API.Models;
using MongoDB.Bson;

namespace Hooop.Server.Controllers
{
    [ApiConventionType(typeof(DefaultApiConventions))]
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        private readonly UserRepository userRepository;

        public UserController(IConfiguration configuration, IWebHostEnvironment env)
        {
            userRepository = new UserRepository(configuration, env);
        }

        // GET: api/user
        /// <summary>
        /// Get all users
        /// </summary>
        /// <returns>array of users</returns>
        [HttpGet]
        public JsonResult Get()
        {
            return new JsonResult(userRepository.GetAll());
        }

        // POST: api/user
        /// <summary>
        /// Adds a new user
        /// </summary>
        /// <param name="user">the new user</param>
        [HttpPost]
        public JsonResult Post(UserDTO bo)
        {
            
            bo.UserId = userRepository.Count() + 1;

            return new JsonResult(userRepository.InsertOne(new User(bo)));
        }
        // PUT: api/user
        /// <summary>
        /// Modifies a user
        /// </summary>
        /// <param name="user">the modified user</param>
        [HttpPut]
        public JsonResult Put(UserDTO bo)
        {
            return new JsonResult(userRepository.EditOne(new User(bo)));
        }

        // DELETE: api/user/5
        /// <summary>
        /// Deletes a user
        /// </summary>
        /// <param name="id">the id of the user to be deleted</param>
        [HttpDelete("{id}")]
        public JsonResult Delete(int id)
        {
            return new JsonResult(userRepository.DeleteOne(id));
        }


        // GET: api/user/5
        /// <summary>
        /// Get the user with given id
        /// </summary>
        /// <param name="id">the id of the user</param>
        /// <returns>The user</returns>
        [HttpGet("{id}")]
        public JsonResult GetUser(int id)
        {
            return new JsonResult(userRepository.GetById(id));
        }




    }
}

