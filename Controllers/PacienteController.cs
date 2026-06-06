using Microsoft.AspNetCore.Mvc;
using CitasApp.Models;
using System.Linq;

namespace CitasApp.Controllers
{
    public class PacienteController : Controller
    {
        
        public IActionResult Index()
        {
            var listaPacientes = DataRepository.Pacientes;
            return View(listaPacientes);
        }

        
        public IActionResult Detalle(int id)
        {
            var paciente = DataRepository.Pacientes.FirstOrDefault(p => p.Id == id);
            if (paciente == null)
            {
                return NotFound(); 
            }
            return View(paciente);
        }
    }
}