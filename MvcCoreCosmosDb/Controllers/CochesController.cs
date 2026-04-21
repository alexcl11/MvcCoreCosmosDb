using Microsoft.AspNetCore.Mvc;
using MvcCoreCosmosDb.Models;
using MvcCoreCosmosDb.Services;
using System.Threading.Tasks;

namespace MvcCoreCosmosDb.Controllers
{
    public class CochesController : Controller
    {
        private ServiceCosmosDb service;
        public CochesController(ServiceCosmosDb service)
        {
            this.service = service;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Index(string accion)
        {
            await this.service.CreateDatabaseAsync();
            ViewData["MENSAJE"] = "Database creada correctamente";            
            return View();
        }
        public async Task<IActionResult> MisCoches()
        {
            List<Coche> coches = await this.service.GetCochesAsync();
            return View(coches);
        }
        [HttpPost]
        public async Task<IActionResult> MisCoches(string marca)
        {
            List<Coche> coches = await this.service.GetCochesMarcaAsync(marca);
            return View(coches);
        }
        public async Task<IActionResult> Details(string id)
        {
            Coche coche = await this.service.FindCocheAsync(id);
            return View(coche);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Coche coche, string existemotor)
        {
            if(existemotor == null)
            {
                coche.Motor = null;
            }
            await this.service.CreateCocheAsync(coche);
            return RedirectToAction("MisCoches");
        }
        public async Task<IActionResult> Delete(string id)
        {
            await this.service.DeleteCocheAsync(id);
            return RedirectToAction("MisCoches");
        }
        public async Task<IActionResult> Edit(string id)
        {
            Coche coche = await this.service.FindCocheAsync(id);
            return View(coche);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Coche coche, string existemotor)
        {
            if (existemotor == null)
            {
                coche.Motor = null;
            }
            await this.service.UpdateCocheAsync(coche);
            return RedirectToAction("MisCoches");
        }
    }
}
