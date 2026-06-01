using StackExchange.Redis;

namespace MvcAwsElasticCache.Helpers
{
    public class HelperCache
    {

        private static Lazy<ConnectionMultiplexer> createConnection = new Lazy<ConnectionMultiplexer>(() =>
        {

            string connectionString = @"cache-coches.r6fkev.ng.0001.use1.cache.amazonaws.com:6379";
            return ConnectionMultiplexer.Connect("connectionString");
        });


        public static ConnectionMultiplexer GetConnection {  get { return createConnection.Value; } }
    }
}
