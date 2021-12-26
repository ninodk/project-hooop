using Hooop.Domain.Gallery;
using Hooop.Domain.Users;
using Hooop.Shared.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Services.Users
{
    public class FakeUserService : IUserService
    {
        private static readonly List<User> users = new();
        static FakeUserService()
        {
            var userFaker = new UserFaker();
            users = userFaker.Generate(3);
        }
        public FakeUserService()
        {

        }
        public async Task<UserResponse.GetIndex> GetIndexAsync(UserRequest.GetIndex request)
        {
            await Task.Delay(100);
            UserResponse.GetIndex response = new();
            response.Users = users.Select(x => new UserDTO.Index
            {
                UserId = x.Id.ToString(),
                Email = x.Email,
                FirstName = x.Name.Firstname,
                LastName = x.Name.Lastname,
                Status = x.UserStatus.ToString(),
            }).ToList();
            return response;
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

        public Task<UserResponse.GetDetail> GetDetailAsync(UserRequest.GetDetail request)
        {
            throw new NotImplementedException();
        }
        /*
        public Task<UserResponse.GetRoleByUserId> GetRoleAsync(UserRequest.GetRoleByUserId request)
        {
            throw new NotImplementedException();
        }
        */
    }
}
