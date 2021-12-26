using Auth0.ManagementApi;
using Auth0.ManagementApi.Models;
using Auth0.ManagementApi.Paging;
using Hooop.Persistence;
using Hooop.Shared.User;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Hooop.Services.Users
{
    public class UserService : IUserService
    {
        private readonly ManagementApiClient _managementApiClient;
        public UserService(ManagementApiClient managementApiClient)
        {
            _managementApiClient = managementApiClient;
        }
        public async Task<UserResponse.GetIndex> GetIndexAsync(UserRequest.GetIndex request)
        {
            UserResponse.GetIndex response = new();
            var users = await _managementApiClient.Users.GetAllAsync(new GetUsersRequest(), new PaginationInfo());
            
            response.Users = users.Select(x => new UserDTO.Index
            {
                UserId = x.UserId,
                Picture = x.Picture,
                Email = x.Email,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Username = x.UserName,
                Status = (x.Blocked ?? false).ToString(),
            }).ToList();

            
            return response;
        }
        /*
        public async Task<UserResponse.GetRoleByUserId> GetRoleAsync(UserRequest.GetRoleByUserId request)
        {
            UserResponse.GetRoleByUserId response = new();
            var role = await _managementApiClient.Users.GetRolesAsync(request.UserId, new PaginationInfo());
            response.Role = role.ToString();
            
            return response;
        }
        */
        public Task<UserResponse.GetDetail> GetDetailAsync(UserRequest.GetDetail request)
        {
            throw new NotImplementedException();
        }
        public Task<UserResponse.Create> CreateAsync(UserRequest.Create request)
        {
            throw new NotImplementedException();
        }
        public Task<UserResponse.Edit> EditAsync(UserRequest.Edit request)
        {
            throw new NotImplementedException();
        }
        public Task DeleteAsync(UserRequest.Delete request)
        {
            throw new NotImplementedException();
        }

        
    }
}
