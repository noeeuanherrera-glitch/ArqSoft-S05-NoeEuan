using Microsoft.AspNetCore.Mvc;
using CitasApp.Models;
using System.Linq;

namespace CitasApp.Controllers
{
    public class MedicoController : Controller
    {
        
        public IActionResult Index()
        {
            var listaMedicos = DataRepository.Medicos;
            return View(listaMedicos);
        }

        public IActionResult Detalle(int id)
        {
            var medico = DataRepository.Medicos.FirstOrDefault(m => m.Id == id);
            if (medico == null)
            {
                return NotFound();
            }
            return View(medico);
        }
    }
}