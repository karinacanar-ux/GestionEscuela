using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionEscuela.Models;

namespace GestionEscuela.Controllers
{
    public class MaestrosController : Controller
    {
        private readonly EscuelaContext _context;

        public MaestrosController(EscuelaContext context)
        {
            _context = context;
        }

        // GET: Maestros
        public async Task<IActionResult> Index(string q)
        {
            var query = _context.Maestros.AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                query = query.Where(m =>
                    m.Nombre.Contains(q) || m.Apellido.Contains(q) ||
                    (m.Especialidad != null && m.Especialidad.Contains(q)) ||
                    (m.Email != null && m.Email.Contains(q))
                );
            }

            ViewBag.Q = q;
            var lista = await query.OrderBy(m => m.Apellido).ThenBy(m => m.Nombre).ToListAsync();
            return View(lista);
        }

        // GET: Maestros/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var maestro = await _context.Maestros
                .FirstOrDefaultAsync(m => m.MaestroId == id);

            if (maestro == null) return NotFound();

            return View(maestro); // Busca Views/Maestros/Details.cshtml
        }

        // GET: Maestros/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Maestros/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaestroId,Nombre,Apellido,Especialidad,Email")] Maestro maestro)
        {
            if (!ModelState.IsValid)
                return View(maestro);

            _context.Add(maestro);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Maestros/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var maestro = await _context.Maestros.FindAsync(id);
            if (maestro == null) return NotFound();

            return View(maestro);
        }

        // POST: Maestros/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaestroId,Nombre,Apellido,Especialidad,Email")] Maestro maestro)
        {
            if (id != maestro.MaestroId) return NotFound();

            if (!ModelState.IsValid)
                return View(maestro);

            try
            {
                _context.Update(maestro);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MaestroExists(maestro.MaestroId)) return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Maestros/Delete/5  (pantalla de confirmación)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var maestro = await _context.Maestros
                .FirstOrDefaultAsync(m => m.MaestroId == id);

            if (maestro == null) return NotFound();

            return View(maestro);
        }

        // POST: Maestros/Delete/5  (confirmado)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var maestro = await _context.Maestros.FindAsync(id);
            if (maestro == null) return RedirectToAction(nameof(Index));

            _context.Maestros.Remove(maestro);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MaestroExists(int id)
        {
            return _context.Maestros.Any(e => e.MaestroId == id);
        }
    }
}

