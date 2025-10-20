using MongoDB.Driver;

namespace QLBaoHiemNhanTho.Models
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext()
        {
            var client = new MongoClient("mongodb://localhost:27017");
            _database = client.GetDatabase("QL_BaoHiem"); 
        }

        public IMongoCollection<AppUser> Users => _database.GetCollection<AppUser>("Users");
        public IMongoCollection<Customer> Customers => _database.GetCollection<Customer>("BaoHiemNhanTho"); 
    }
}
