using Microsoft.AspNetCore.Mvc;
using CitasApp.Models;
using System.Linq;

namespace CitasApp.Controllers
{
    public class CitaController : Controller
    {
        
        public IActionResult Index()
        {
           
            var agendaCompleta = DataRepository.Citas.Select(c => new CitaDetalleViewModel
            {
                Id = c.Id,
                Fecha = c.Fecha,
                Hora = c.Hora,
                Motivo = c.Motivo,
                Estado = c.Estado,
                NombrePaciente = DataRepository.Pacientes.FirstOrDefault(p => p.Id == c.PacienteId)?.Nombre + " " + DataRepository.Pacientes.FirstOrDefault(p => p.Id == c.PacienteId)?.Apellido,
                NombreMedico = DataRepository.Medicos.FirstOrDefault(m => m.Id == c.MedicoId)?.Nombre
            }).ToList();

            return View(agendaCompleta);
        }

       
        public IActionResult PorPaciente(int pacienteId)
        {
            var citasFiltradas = DataRepository.Citas
                .Where(c => c.PacienteId == pacienteId)
                .Select(c => new CitaDetalleViewModel
                {
                    Id = c.Id,
                    Fecha = c.Fecha,
                    Hora = c.Hora,
                    Motivo = c.Motivo,
                    Estado = c.Estado,
                    NombrePaciente = DataRepository.Pacientes.FirstOrDefault(p => p.Id == c.PacienteId)?.Nombre + " " + DataRepository.Pacientes.FirstOrDefault(p => p.Id == c.PacienteId)?.Apellido,
                    NombreMedico = DataRepository.Medicos.FirstOrDefault(m => m.Id == c.MedicoId)?.Nombre
                }).ToList();

            ViewBag.PacienteId = pacienteId; 
            return View(citasFiltradas);
        }
    }

    
    public class CitaDetalleViewModel
    {
        public int Id { get; set; }
        public DateOnly Fecha { get; set; }
        public TimeOnly Hora { get; set; }
        public string Motivo { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string? NombrePaciente { get; set; }
        public string? NombreMedico { get; set; }
    }
}