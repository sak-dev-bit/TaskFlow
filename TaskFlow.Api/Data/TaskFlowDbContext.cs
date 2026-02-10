using MongoDB.Driver;

namespace TaskFlow.Api.Data
{
    public class TaskFlowDbContext
    {
        private readonly IMongoClient _mongoClient;

        public TaskFlowDbContext(IMongoClient mongoClient)
        {
            _mongoClient = mongoClient;
        }

        public IMongoClient GetClient()
        {
            return _mongoClient;
        }
    }
}
