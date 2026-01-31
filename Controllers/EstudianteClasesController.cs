using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionEscuela.Models;

public class EstudianteClasesController : Controller
{
    private readonly EscuelaContext _context;

    public EstudianteClasesController(EscuelaContext context)
    {
        _context = context;
    }

    // GET: EstudianteClases/Create
    public async Task<IActionResult> Create()
    {
        ViewBag.Estudiantes = new SelectList(
            await _context.Estudiantes
                .OrderBy(e => e.Apellido)
                .Select(e => new
                {
                    e.EstudianteId,
                    NombreCompleto = e.Apellido + " " + e.Nombre
                })
                .ToListAsync(),
            "EstudianteId",
            "NombreCompleto"
        );

        ViewBag.Clases = new SelectList(
            await _context.Clases
                .OrderBy(c => c.NombreClase)
                .ToListAsync(),
            "ClaseId",
            "NombreClase"
        );

        return View();
    }

    // POST: EstudianteClases/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int estudianteId, int claseId)
    {
        if (estudianteId == 0 || claseId == 0)
        {
            ModelState.AddModelError("", "Debe seleccionar estudiante y clase.");
            return await Create();
        }

        bool existe = await _context.EstudianteClases
            .AnyAsync(ec => ec.EstudianteId == estudianteId && ec.ClaseId == claseId);

        if (existe)
        {
            ModelState.AddModelError("", "El estudiante ya está asignado a esta clase.");
            return await Create();
        }

        _context.EstudianteClases.Add(new EstudianteClase
        {
            EstudianteId = estudianteId,
            ClaseId = claseId
        });

        await _context.SaveChangesAsync();

        TempData["ok"] = "Asignación realizada correctamente.";
        return RedirectToAction(nameof(Create));
    }
}

