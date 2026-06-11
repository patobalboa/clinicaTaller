using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using clinicaApp3.Models;

/// <summary>
/// CONTROLADOR DE TRATAMIENTOS
/// Gestiona los tratamientos medicos vinculados a citas.
/// </summary>
public class TratamientoesController : Controller
{
    private readonly ClinicaMedicaContext _context;
    private const int RegistrosPorPagina = 5;

    public TratamientoesController(ClinicaMedicaContext context)
    {
        _context = context;
    }

    // GET: TRATAMIENTOS - Listado paginado con datos de la cita
    public async Task<IActionResult> Index(int pagina = 1)
    {
        int totalRegistros = await _context.Tratamientos.CountAsync();
        int totalPaginas = (int)Math.Ceiling((double)totalRegistros / RegistrosPorPagina);

        if (pagina < 1) pagina = 1;
        if (pagina > totalPaginas && totalPaginas > 0) pagina = totalPaginas;

        // Incluimos la Cita para poder mostrar su fecha/hora en la tabla.
        var tratamientos = await _context.Tratamientos
            .Include(t => t.Cita)
            .OrderByDescending(t => t.FechaRegistro)
            .Skip((pagina - 1) * RegistrosPorPagina)
            .Take(RegistrosPorPagina)
            .ToListAsync();

        ViewBag.PaginaActual = pagina;
        ViewBag.TotalPaginas = totalPaginas;
        ViewBag.TotalRegistros = totalRegistros;

        return View(tratamientos);
    }

    // GET: TRATAMIENTOES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var tratamiento = await _context.Tratamientos
            .Include(t => t.Cita)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (tratamiento == null) return NotFound();
        return View(tratamiento);
    }

    // GET: TRATAMIENTOES/Create
    public async Task<IActionResult> Create()
    {
        // SelectList de citas para el combo del formulario.
        ViewBag.CitaId = new SelectList(
            await _context.Citas.OrderByDescending(c => c.FechaHora).ToListAsync(),
            "Id", "FechaHora");
        return View();
    }

    // POST: TRATAMIENTOES/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,CitaId,Notas,FechaRegistro")] Tratamiento tratamiento)
    {
        // Si no se especifico fecha, usamos la fecha y hora actual del servidor.
        if (tratamiento.FechaRegistro == null)
            tratamiento.FechaRegistro = DateTime.Now;

        if (ModelState.IsValid)
        {
            _context.Add(tratamiento);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.CitaId = new SelectList(await _context.Citas.ToListAsync(), "Id", "FechaHora", tratamiento.CitaId);
        return View(tratamiento);
    }

    // GET: TRATAMIENTOES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var tratamiento = await _context.Tratamientos.FindAsync(id);
        if (tratamiento == null) return NotFound();
        ViewBag.CitaId = new SelectList(await _context.Citas.ToListAsync(), "Id", "FechaHora", tratamiento.CitaId);
        return View(tratamiento);
    }

    // POST: TRATAMIENTOES/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,CitaId,Notas,FechaRegistro")] Tratamiento tratamiento)
    {
        if (id != tratamiento.Id) return NotFound();
        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(tratamiento);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TratamientoExiste(tratamiento.Id))
                    return NotFound();
                else
                    throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewBag.CitaId = new SelectList(await _context.Citas.ToListAsync(), "Id", "FechaHora", tratamiento.CitaId);
        return View(tratamiento);
    }

    // GET: TRATAMIENTOES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var tratamiento = await _context.Tratamientos
            .Include(t => t.Cita)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (tratamiento == null) return NotFound();
        return View(tratamiento);
    }

    // POST: TRATAMIENTOES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var tratamiento = await _context.Tratamientos.FindAsync(id);
        if (tratamiento != null)
            _context.Tratamientos.Remove(tratamiento);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool TratamientoExiste(int? id)
    {
        return _context.Tratamientos.Any(e => e.Id == id);
    }
}
