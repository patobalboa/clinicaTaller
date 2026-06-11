using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using clinicaApp3.Models;

/// <summary>
/// CONTROLADOR DE ESPECIALIDADES
/// Gestiona las especialidades medicas: Cardiologia, Pediatria, etc.
/// </summary>
public class EspecialidadsController : Controller
{
    private readonly ClinicaMedicaContext _context;
    private const int RegistrosPorPagina = 5;

    public EspecialidadsController(ClinicaMedicaContext context)
    {
        _context = context;
    }

    // GET: ESPECIALIDADES - Listado paginado
    public async Task<IActionResult> Index(int pagina = 1)
    {
        int totalRegistros = await _context.Especialidads.CountAsync();
        int totalPaginas = (int)Math.Ceiling((double)totalRegistros / RegistrosPorPagina);

        if (pagina < 1) pagina = 1;
        if (pagina > totalPaginas && totalPaginas > 0) pagina = totalPaginas;

        var especialidades = await _context.Especialidads
            .OrderBy(e => e.Descripcion)
            .Skip((pagina - 1) * RegistrosPorPagina)
            .Take(RegistrosPorPagina)
            .ToListAsync();

        ViewBag.PaginaActual = pagina;
        ViewBag.TotalPaginas = totalPaginas;
        ViewBag.TotalRegistros = totalRegistros;

        return View(especialidades);
    }

    // GET: ESPECIALIDADS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var especialidad = await _context.Especialidads.FirstOrDefaultAsync(m => m.Id == id);
        if (especialidad == null) return NotFound();
        return View(especialidad);
    }

    // GET: ESPECIALIDADS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ESPECIALIDADS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Descripcion")] Especialidad especialidad)
    {
        if (ModelState.IsValid)
        {
            _context.Add(especialidad);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(especialidad);
    }

    // GET: ESPECIALIDADS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var especialidad = await _context.Especialidads.FindAsync(id);
        if (especialidad == null) return NotFound();
        return View(especialidad);
    }

    // POST: ESPECIALIDADS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Descripcion")] Especialidad especialidad)
    {
        if (id != especialidad.Id) return NotFound();
        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(especialidad);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EspecialidadExiste(especialidad.Id))
                    return NotFound();
                else
                    throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(especialidad);
    }

    // GET: ESPECIALIDADS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var especialidad = await _context.Especialidads.FirstOrDefaultAsync(m => m.Id == id);
        if (especialidad == null) return NotFound();
        return View(especialidad);
    }

    // POST: ESPECIALIDADS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var especialidad = await _context.Especialidads.FindAsync(id);
        if (especialidad != null)
            _context.Especialidads.Remove(especialidad);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool EspecialidadExiste(int? id)
    {
        return _context.Especialidads.Any(e => e.Id == id);
    }
}
