namespace Hooop.Server.Data
{
    public class HooopDataInitializer
    {
        private readonly HooopContext _dbContext;

        public HooopDataInitializer(HooopContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void InitializeData()
        {
            _dbContext.Database.EnsureDeleted();
            if(_dbContext.Database.EnsureCreated())
            {
                //seeding the database with hooop, see DBContext               
            }
        }
    }
}