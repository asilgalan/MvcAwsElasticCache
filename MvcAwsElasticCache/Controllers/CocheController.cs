using Microsoft.AspNetCore.Mvc;
using MvcAwsElasticCache.Models;
using MvcAwsElasticCache.Repositories;
using MvcAwsElasticCache.Services;
using System.Threading.Tasks;

namespace MvcAwsElasticCache.Controllers
{
    public class CocheController : Controller
    {

        private readonly RepositoryCoche repositoryCoche;

        private readonly ServicesAwsCache servicesAwsCache;
        public CocheController(RepositoryCoche repositoryCoche, ServicesAwsCache services) { 
        

            this.repositoryCoche = repositoryCoche;
            this.servicesAwsCache = services;
        }
        public IActionResult Index()
        {


            List<Coche> coches = this.repositoryCoche.GetCoches();
            return View(coches);
        }

        public IActionResult Details(int id)
        {


            Coche coches = this.repositoryCoche.GetCoche(id);
            return View(coches);
        }

        public async Task<IActionResult> Favoritos()
        {

            List<Coche> coches =  await this.servicesAwsCache.GetCochesAsync();

            return View(coches);
        }


        public async Task<IActionResult> SeleccionarFavoritos(int id)
        {
              Coche favorito =  this.repositoryCoche.GetCoche(id);
            await this.servicesAwsCache.AddFavorito(favorito);


            return RedirectToAction("Favoritos");
        }
        public async Task<IActionResult> DeleteFavoritos(int id)
        {
            await this.servicesAwsCache.eliminarFavorito(id);
            return RedirectToAction("Favoritos");
        }



    }
}
