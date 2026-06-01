using MvcAwsElasticCache.Helpers;
using MvcAwsElasticCache.Models;
using Newtonsoft.Json;
using StackExchange.Redis;

namespace MvcAwsElasticCache.Services
{
    public class ServicesAwsCache
    {


        private IDatabase database;

        public ServicesAwsCache()
        {

            this.database = HelperCache.GetConnection.GetDatabase();
        }

        public async Task<List<Coche>> GetCochesAsync() {

            string coches = await this.database.StringGetAsync("favoritos");

            if (coches == null)
            {

                return null;

            }
            else
            {

                List<Coche> result = JsonConvert.DeserializeObject<List<Coche>>(coches);

                return result;
            }

        
        }
        public async Task AddFavorito(Coche car)
        { 
            List<Coche> coches = await this.GetCochesAsync();

            if(coches == null)
            {
                coches=new List<Coche>();
            }


            coches.Add(car);

            string json=JsonConvert.SerializeObject(coches);
            await this.database.StringSetAsync("favoritos",json,TimeSpan.FromMinutes(30));


        }

        public async Task eliminarFavorito(int idCar) {
            List<Coche> coches = await this.GetCochesAsync();

            if (coches != null)
            {
                Coche cocheliminar = coches.FirstOrDefault(X => X.IdCoche== idCar);

                coches.Remove(cocheliminar);
            }
            if (coches.Count() == 0)
            {
                await this.database.KeyDeleteAsync("favoritos");
            }
            else
            {
                 string json=JsonConvert.SerializeObject(coches);
            await this.database.StringSetAsync("favoritos",json,TimeSpan.FromMinutes(30));

            }


        }
    }
}
