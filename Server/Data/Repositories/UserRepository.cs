using System.Collections.Generic;
using System.Linq;
using Hooop.Domain;
using Microsoft.EntityFrameworkCore;

namespace Hooop.Server.Data.Repositories
{
    public class UserRepository : Domain.Repo.IUserRepository
    {
        private readonly HooopContext _context;
        private readonly DbSet<User> _users;

        public UserRepository(HooopContext dbContext)
        {
            _context = dbContext;
            _users = dbContext.Users;

        }

        public IEnumerable<User> GetAll()
        {
            return _users.ToList();
        }

        public User GetBy(int id)
        {
            return _users.SingleOrDefault(r => r.Id == id);
        }

        public void Add(User user)
        {
            _users.Add(user);
        }

        public void Update(User user)
        {
            _context.Update(user);
        }

        public void Delete(User user)
        {
            _users.Remove(user);
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}