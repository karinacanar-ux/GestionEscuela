using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionEscuela.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GestionEscuela.Controllers
{
    public class ClasesController : Controller
    {
        private readonly EscuelaContext _context;

        public ClasesController(EscuelaContext context)
        {
            _context = context;
        }

        // ====== LISTAS (dropdowns) ======
        private static readonly List<string> Aulas = new()
        {
            "Aula 201", "Aula 202", "Aula 203", "Aula 204", "Aula 205"
        };

        private static readonly List<string> Horarios = new()
        {
            "08:00 a 08:50",
            "09:00 a 09:50",
            "10:00 a 10:50",
            "11:10 a 12:00",
            "12:10 a 13:00"
        };

        private static readonly List<string> NombresClase = new()
        {
            "Matemáticas",
            "Lenguaje",
            "Inglés",
            "Arte",
            "Educación Física"
        };

        // Convierte lista string -> SelectListItem
        private static List<SelectListItem> ToSelectList(IEnumerable<string> items)
        {
            return items.Select(x => new SelectListItem { Value = x, Text = x }).ToList();
        }

        /// <summary>
        /// Carga combos para Create/Edit.
        /// Si aulaSeleccionada tiene valor: Horarios se filtran (solo disponibles).
        /// Si claseIdEditar tiene valor: se permite mantener el horario actual del registro.
        /// </summary>
        private async Task CargarCombosAsync(string? aulaSeleccionada = null, int? claseIdEditar = null)
        {
            ViewBag.Materias = ToSelectList(NombresClase);
            ViewBag.Aulas = ToSelectList(Aulas);

            var horariosDisponibles = new List<string>(Horarios);

            if (!string.IsNullOrWhiteSpace(aulaSeleccionada))
            {
                var ocupados = await _context.Clases
                    .AsNoTracking()
                    .Where(c => c.Aula == aulaSeleccionada && (claseIdEditar == null || c.ClaseId != claseIdEditar))
                    .Select(c => c.Horario)
                    .ToListAsync();

                horariosDisponibles = Horarios
                    .Where(h => !ocupados.Contains(h))
                    .ToList();

                // si estamos editando, permitir el horario actual aunque "figure ocupado"
                if (claseIdEditar != null)
                {
                    var actual = await _context.Clases
                        .AsNoTracking()
                        .Where(c => c.ClaseId == claseIdEditar)
                        .Select(c => c.Horario)
                        .FirstOrDefaultAsync();

                    if (!string.IsNullOrWhiteSpace(actual) && !horariosDisponibles.Contains(actual))
                        horariosDisponibles.Add(actual);
                }

                horariosDisponibles = horariosDisponibles.OrderBy(x => x).ToList();
            }

            ViewBag.Horarios = ToSelectList(horariosDisponibles);
        }

        // =========================================================
        // ✅ ENDPOINT PARA TU JS: /Clases/HorariosDisponibles?aula=...
        // =========================================================
        [HttpGet]
        public async Task<IActionResult> HorariosDisponibles(string aula)
        {
            if (string.IsNullOrWhiteSpace(aula))
                return Json(new List<string>());

            // Horarios ocupados en esa aula
            var ocupados = await _context.Clases
                .AsNoTracking()
                .Where(c => c.Aula == aula)
                .Select(c => c.Horario)
                .ToListAsync();

            // Solo devolver los no ocupados
            var disponibles = Horarios
                .Where(h => !ocupados.Contains(h))
                .ToList();

            return Json(disponibles);
        }

        // ====== INDEX ======
        public async Task<IActionResult> Index()
        {
            var clases = await _context.Clases
                .AsNoTracking()
                .OrderBy(c => c.Aula)
                .ThenBy(c => c.Horario)
                .ToListAsync();

            return View(clases);
        }

        // ====== DETAILS ======
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var clase = await _context.Clases
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.ClaseId == id);

            if (clase == null) return NotFound();

            return View(clase);
        }

        // ====== CREATE (GET) ======
        public async Task<IActionResult> Create()
        {
            // al iniciar, mostrar todos los horarios (tu JS luego filtra cuando elijas aula)
            await CargarCombosAsync();
            return View();
        }

        // ====== CREATE (POST) ======
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ClaseId,NombreClase,Aula,Horario")] Clase clase)
        {
            // Bloqueo: no permitir repetir Aula + Horario
            if (!string.IsNullOrWhiteSpace(clase.Aula) && !string.IsNullOrWhiteSpace(clase.Horario))
            {
                bool ocupado = await _context.Clases
                    .AnyAsync(c => c.Aula == clase.Aula && c.Horario == clase.Horario);

                if (ocupado)
                    ModelState.AddModelError("Horario", $"Ese horario ya está ocupado en {clase.Aula}. Elige otro.");
            }

            if (!ModelState.IsValid)
            {
                await CargarCombosAsync(clase.Aula);
                return View(clase);
            }

            _context.Add(clase);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ====== EDIT (GET) ======
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var clase = await _context.Clases.FindAsync(id);
            if (clase == null) return NotFound();

            await CargarCombosAsync(clase.Aula, clase.ClaseId);
            return View(clase);
        }

        // ====== EDIT (POST) ======
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ClaseId,NombreClase,Aula,Horario")] Clase clase)
        {
            if (id != clase.ClaseId) return NotFound();

            bool ocupado = await _context.Clases
                .AnyAsync(c => c.ClaseId != clase.ClaseId && c.Aula == clase.Aula && c.Horario == clase.Horario);

            if (ocupado)
                ModelState.AddModelError("Horario", $"Ya existe una clase registrada en {clase.Aula} en el horario {clase.Horario}.");

            if (!ModelState.IsValid)
            {
                await CargarCombosAsync(clase.Aula, clase.ClaseId);
                return View(clase);
            }

            try
            {
                _context.Update(clase);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Clases.AnyAsync(e => e.ClaseId == clase.ClaseId))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // ====== DELETE (GET - Confirmación) ======
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var clase = await _context.Clases
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.ClaseId == id);

            if (clase == null) return NotFound();

            return View(clase);
        }

        // ====== DELETE (POST - Eliminar) ======
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool tieneEstudiantes = await _context.EstudianteClases
                .AnyAsync(ec => ec.ClaseId == id);

            if (tieneEstudiantes)
            {
                TempData["Error"] = "No se puede eliminar la clase porque tiene estudiantes asignados.";
                return RedirectToAction(nameof(Delete), new { id });
            }

            var clase = await _context.Clases.FindAsync(id);
            if (clase != null)
            {
                _context.Clases.Remove(clase);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
