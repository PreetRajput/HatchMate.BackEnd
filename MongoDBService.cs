using MongoDB.Bson;
using MongoDB.Driver;
using System.Diagnostics;

namespace WebApplication1
{
    public class MongoDBService
    {

        private readonly IMongoDatabase _database;
        public MongoDBService(IConfiguration config)
        {
            var connectionUri = config.GetConnectionString("MongoDb");
            var databaseName= config["MongoDbName"];
            Console.WriteLine(databaseName);

              var settings = MongoClientSettings.FromConnectionString(connectionUri);

            // Set the ServerApi field of the settings object to set the version of the Stable API on the client
            settings.ServerApi = new ServerApi(ServerApiVersion.V1);

            var client = new MongoClient(settings);
            _database = client.GetDatabase(databaseName);
            Console.WriteLine(_database);
            try
            {
                var result = client.GetDatabase("admin").RunCommand<BsonDocument>(new BsonDocument("ping", 1));
                Console.WriteLine("Pinged your deployment. You successfully connected to MongoDB!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("asdasdasdasdadsasdasd");

                Console.WriteLine(ex);
            }

        }
        public IMongoCollection<T> GetCollection<T>(string name)
        {
            return _database.GetCollection<T>(name);
        }

    }
}
