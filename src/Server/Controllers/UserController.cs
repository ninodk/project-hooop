using Hooop.Shared.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Hooop.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrator")]
    public class UserController : ControllerBase
    {
        private readonly IUserService userService;
        public UserController(IUserService userService)
        {
            this.userService = userService;
        }
        [HttpGet]
        public Task<UserResponse.GetIndex> GetIndexAsync([FromQuery] UserRequest.GetIndex request)
        {
            return userService.GetIndexAsync(request);
        }
        /*
        [HttpGet]
        public Task<UserResponse.GetRoleByUserId> GetRoleAsync([FromQuery] UserRequest.GetRoleByUserId request)
        {
            return userService.GetRoleAsync(request);
        }
        */

    }
}
