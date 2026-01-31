using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionEscuela.Models;

namespace GestionEscuela.Controllers
{
    public class ConsultasController : Controller
    {
        private readonly EscuelaContext _context;

        public ConsultasController(EscuelaContext context)
        {
            _context = context;
        }

        // 1) Estudiantes por clase
        public async Task<IActionResult> EstudiantesPorClase()
        {
            var clases = await _context.Set<Clase>()
                .OrderBy(c => c.NombreClase)
                .ToListAsync();

            var data = await _context.Set<EstudianteClase>()
                .Include(ec => ec.Estudiante)
                .Include(ec => ec.Clase)
                .OrderBy(ec => ec.Clase.NombreClase)
                .ThenBy(ec => ec.Estudiante.Apellido)
                .ThenBy(ec => ec.Estudiante.Nombre)
                .ToListAsync();

            ViewBag.Clases = clases;
            return View(data);
        }

        // 2) Clases por profesor
        public async Task<IActionResult> ClasesPorProfesor()
        {
            var maestros = await _context.Set<Maestro>()
                .OrderBy(m => m.Apellido)
                .ThenBy(m => m.Nombre)
                .ToListAsync();

            var data = await _context.Set<MaestroClase>()
                .Include(mc => mc.Maestro)
                .Include(mc => mc.Clase)
                .OrderBy(mc => mc.Maestro.Apellido)
                .ThenBy(mc => mc.Maestro.Nombre)
                .ThenBy(mc => mc.Clase.NombreClase)
                .ToListAsync();

            ViewBag.Maestros = maestros;
            return View(data);
        }

        // 3) Resumen general
        public async Task<IActionResult> ResumenGeneral()
        {
            ViewBag.TotalEstudiantes = await _context.Set<Estudiante>().CountAsync();
            ViewBag.TotalMaestros = await _context.Set<Maestro>().CountAsync();
            ViewBag.TotalClases = await _context.Set<Clase>().CountAsync();
            ViewBag.TotalAsignacionesMaestro = await _context.Set<MaestroClase>().CountAsync();
            ViewBag.TotalAsignacionesEstudiante = await _context.Set<EstudianteClase>().CountAsync();

            // Top 5 clases con más estudiantes
            var topClases = await _context.Set<EstudianteClase>()
                .Include(ec => ec.Clase)
                .GroupBy(ec => ec.Clase.NombreClase)
                .Select(g => new { Clase = g.Key, Cantidad = g.Count() })
                .OrderByDescending(x => x.Cantidad)
                .Take(5)
                .ToListAsync();

            ViewBag.TopClases = topClases;

            return View();
        }
    }
}
