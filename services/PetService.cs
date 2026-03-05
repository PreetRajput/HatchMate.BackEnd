using models.Entities;
using MongoDB.Driver;

namespace WebApplication1.services
{
    public class PetService
    {
        public IMongoCollection<PetEntity> _pet;
        public PetService(MongoDBService mongo)
        {
            _pet = mongo.GetCollection<PetEntity>("PetDetails");

        }
    }
}
