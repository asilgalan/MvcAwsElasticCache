using MvcAwsElasticCache.Models;
using System.Xml.Linq;

namespace MvcAwsElasticCache.Repositories
{
    public class RepositoryCoche
    {

        private XDocument document;
        public RepositoryCoche() {


            string path = "MvcAwsElasticCache.Documents.coches.xml";
            Stream stream=this.GetType().Assembly.GetManifestResourceStream(path);
            this.document=XDocument.Load(stream);
        }

        public List<Coche> GetCoches()
        {
            var consulta = from datos in this.document.Descendants("coche")
                           select new Coche
                           {
                               IdCoche = int.Parse(datos.Element("idcoche").Value),
                               Imagen = datos.Element("imagen").Value,
                               Marca = datos.Element("marca").Value,
                               Modelo = datos.Element("modelo").Value
                           };


            return consulta.ToList();
        }

        public Coche GetCoche(int id)
        {
            return this.GetCoches().FirstOrDefault(X => X.IdCoche==id);
        }
    }
}
