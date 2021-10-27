using System.Collections.Generic;

namespace Hooop.Domain.Repo
{
    public interface IUserRepository
    {
        User GetBy(int id);
        IEnumerable<User> GetAll();
        void Add(User user);
        void Delete(User user);
        void Update(User user);
        void SaveChanges();
    }
}