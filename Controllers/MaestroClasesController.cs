using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using GestionEscuela.Models;
using GestionEscuela.ViewModels;

namespace GestionEscuela.Controllers
{
    public class MaestroClasesController : Controller
    {
        private readonly EscuelaContext _context;

        public MaestroClasesController(EscuelaContext context)
        {
            _context = context;
        }

        // =========================
        // AUXILIARES (NORMALIZA TILDES)
        // =========================
        private static string Normalizar(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return "";

            // Quita tildes: Inglés -> Ingles
            var normalized = texto.Normalize(System.Text.NormalizationForm.FormD);
            var sb = new System.Text.StringBuilder();

            foreach (var ch in normalized)
            {
                var uc = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(ch);
                if (uc != System.Globalization.UnicodeCategory.NonSpacingMark)
                    sb.Append(ch);
            }

            return sb.ToString()
                .Normalize(System.Text.NormalizationForm.FormC)
                .Trim()
                .ToLowerInvariant();
        }

        private static bool CoincideEspecialidad(string especialidad, string nombreClase)
        {
            if (string.IsNullOrWhiteSpace(especialidad) || string.IsNullOrWhiteSpace(nombreClase))
                return false;

            var e = Normalizar(especialidad);
            var c = Normalizar(nombreClase);

            // equivalencias comunes
            if (c.Contains("english")) c = c.Replace("english", "ingles");

            // ejemplo: especialidad "matematica" debe coincidir con "matematicas 1"
            return c.Contains(e) || e.Contains(c);
        }

        // =========================
        // GET: MaestroClases (LISTA)
        // =========================
        public async Task<IActionResult> Index()
        {
            var data = await _context.Set<MaestroClase>()
                .Include(mc => mc.Maestro)
                .Include(mc => mc.Clase)
                .ToListAsync();

            return View(data);
        }

        // =========================
        // GET: MaestroClases/Create (PANTALLA)
        // =========================
        public async Task<IActionResult> Create()
        {
            var vm = new MaestroClaseCreateVM();

            vm.Maestros = await _context.Set<Maestro>()
                .OrderBy(m => m.Apellido)
                .ThenBy(m => m.Nombre)
                .Select(m => new SelectListItem
                {
                    Value = m.MaestroId.ToString(),
                    Text = $"{m.Nombre} {m.Apellido} ({m.Especialidad})"
                })
                .ToListAsync();

            // Se llena por AJAX
            vm.Clases = new List<SelectListItem>();

            // Tabla inferior (asignaciones actuales)
            vm.AsignacionesActuales = await _context.Set<MaestroClase>()
                .Include(mc => mc.Maestro)
                .Include(mc => mc.Clase)
                .OrderByDescending(mc => mc.MaestroClaseId)
                .Select(mc => new AsignacionFilaVM
                {
                    MaestroClaseId = mc.MaestroClaseId,
                    Maestro = mc.Maestro != null ? (mc.Maestro.Nombre + " " + mc.Maestro.Apellido) : "",
                    Especialidad = mc.Maestro != null ? mc.Maestro.Especialidad : "",
                    Clase = mc.Clase != null ? mc.Clase.NombreClase : "",
                    Aula = mc.Clase != null ? mc.Clase.Aula : "",
                    Horario = mc.Clase != null ? mc.Clase.Horario : ""
                })
                .ToListAsync();

            return View(vm);
        }

        // =========================
        // GET: /MaestroClases/GetClasesPermitidas?maestroId=3
        // (RUTA FIJA PARA QUE NO DÉ 404)
        // =========================
        [HttpGet("/MaestroClases/GetClasesPermitidas")]
        public async Task<IActionResult> GetClasesPermitidas(int maestroId)
        {
            var maestro = await _context.Set<Maestro>()
                .FirstOrDefaultAsync(m => m.MaestroId == maestroId);

            if (maestro == null)
                return Json(new List<object>());

            var clases = await _context.Set<Clase>()
                .OrderBy(c => c.NombreClase)
                .ToListAsync();

            var permitidas = clases
                .Where(c => CoincideEspecialidad(maestro.Especialidad, c.NombreClase))
                .Select(c => new
                {
                    value = c.ClaseId,
                    text = $"{c.NombreClase} - {c.Aula} - {c.Horario}"
                })
                .ToList();

            return Json(permitidas);
        }

        // =========================
        // POST: MaestroClases/Create (GUARDAR ASIGNACIÓN)
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MaestroClaseCreateVM vm)
        {
            // Validación básica
            if (vm.MaestroId <= 0 || vm.ClaseId <= 0)
            {
                ModelState.AddModelError("", "Selecciona un profesor y una clase.");
            }

            // Verifica profesor y clase
            var maestro = await _context.Set<Maestro>().FindAsync(vm.MaestroId);
            var clase = await _context.Set<Clase>().FindAsync(vm.ClaseId);

            if (maestro == null || clase == null)
            {
                ModelState.AddModelError("", "Profesor o clase no encontrados.");
            }
            else
            {
                // Validación por especialidad (con tildes normalizadas)
                if (!CoincideEspecialidad(maestro.Especialidad, clase.NombreClase))
                {
                    ModelState.AddModelError("",
                        $"La especialidad del profesor ({maestro.Especialidad}) no coincide con la clase ({clase.NombreClase}).");
                }

                // Evitar duplicados
                bool existe = await _context.Set<MaestroClase>()
                    .AnyAsync(x => x.MaestroId == vm.MaestroId && x.ClaseId == vm.ClaseId);

                if (existe)
                {
                    ModelState.AddModelError("", "Esta asignación ya existe.");
                }
            }

            if (!ModelState.IsValid)
            {
                // Recargar listas para que no se rompa la vista
                vm.Maestros = await _context.Set<Maestro>()
                    .OrderBy(m => m.Apellido)
                    .ThenBy(m => m.Nombre)
                    .Select(m => new SelectListItem
                    {
                        Value = m.MaestroId.ToString(),
                        Text = $"{m.Nombre} {m.Apellido} ({m.Especialidad})"
                    })
                    .ToListAsync();

                vm.Clases = new List<SelectListItem>();

                vm.AsignacionesActuales = await _context.Set<MaestroClase>()
                    .Include(mc => mc.Maestro)
                    .Include(mc => mc.Clase)
                    .OrderByDescending(mc => mc.MaestroClaseId)
                    .Select(mc => new AsignacionFilaVM
                    {
                        MaestroClaseId = mc.MaestroClaseId,
                        Maestro = mc.Maestro != null ? (mc.Maestro.Nombre + " " + mc.Maestro.Apellido) : "",
                        Especialidad = mc.Maestro != null ? mc.Maestro.Especialidad : "",
                        Clase = mc.Clase != null ? mc.Clase.NombreClase : "",
                        Aula = mc.Clase != null ? mc.Clase.Aula : "",
                        Horario = mc.Clase != null ? mc.Clase.Horario : ""
                    })
                    .ToListAsync();

                return View(vm);
            }

            // Guardar asignación
            var asignacion = new MaestroClase
            {
                MaestroId = vm.MaestroId,
                ClaseId = vm.ClaseId
            };

            _context.Set<MaestroClase>().Add(asignacion);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Create));
        }
    }
}
