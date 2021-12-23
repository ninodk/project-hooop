using Hooop.Domain.Users;
using Hooop.Persistence;
using Hooop.Shared.User;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Services.Users
{
    public class UserService : IUserService
    {
        private readonly ArtworkDbContext _dbContext;
        private readonly DbSet<User> _users;
        public UserService(ArtworkDbContext dbContext)
        {
            _dbContext = dbContext;
            _users = dbContext.Users;
        }
        public Task<UserResponse.GetIndex> GetIndexAsync(UserRequest.GetIndex request)
        {
            throw new NotImplementedException(); ;   
        }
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
