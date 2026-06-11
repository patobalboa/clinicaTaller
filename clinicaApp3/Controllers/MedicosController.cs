using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using clinicaApp3.Models;

/// <summary>
/// CONTROLADOR DE MEDICOS
/// Gestiona el CRUD completo para los medicos de la clinica.
/// Incluye paginacion para mejorar el rendimiento con muchos registros.
/// </summary>
public class MedicosController : Controller
{
    private readonly ClinicaMedicaContext _context;
    private const int RegistrosPorPagina = 5;

    public MedicosController(ClinicaMedicaContext context)
    {
        _context = context;
    }

    // GET: MEDICOS - Listado con paginacion
    public async Task<IActionResult> Index(int pagina = 1)
    {
        int totalRegistros = await _context.Medicos.CountAsync();
        int totalPaginas = (int)Math.Ceiling((double)totalRegistros / RegistrosPorPagina);

        if (pagina < 1) pagina = 1;
        if (pagina > totalPaginas && totalPaginas > 0) pagina = totalPaginas;

        var medicos = await _context.Medicos
            .OrderBy(m => m.Apellido)
            .Skip((pagina - 1) * RegistrosPorPagina)
            .Take(RegistrosPorPagina)
            .ToListAsync();

        ViewBag.PaginaActual = pagina;
        ViewBag.TotalPaginas = totalPaginas;
        ViewBag.TotalRegistros = totalRegistros;

        return View(medicos);
    }

    // GET: MEDICOS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var medico = await _context.Medicos.FirstOrDefaultAsync(m => m.Id == id);
        if (medico == null) return NotFound();
        return View(medico);
    }

    // GET: MEDICOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: MEDICOS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Nombre,Apellido,Especialidad,Telefono,Email")] Medico medico)
    {
        if (!string.IsNullOrWhiteSpace(medico.Email))
        {
            bool emailExiste = await _context.Medicos.AnyAsync(m => m.Email == medico.Email);
            if (emailExiste)
                ModelState.AddModelError("Email", "El correo electronico ya esta registrado.");
        }

        if (ModelState.IsValid)
        {
            if (!string.IsNullOrWhiteSpace(medico.Nombre))
                medico.Nombre = char.ToUpper(medico.Nombre[0]) + medico.Nombre.Substring(1).ToLower();
            if (!string.IsNullOrWhiteSpace(medico.Apellido))
                medico.Apellido = char.ToUpper(medico.Apellido[0]) + medico.Apellido.Substring(1).ToLower();

            _context.Add(medico);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(medico);
    }

    // GET: MEDICOS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var medico = await _context.Medicos.FindAsync(id);
        if (medico == null) return NotFound();
        return View(medico);
    }

    // POST: MEDICOS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Nombre,Apellido,Especialidad,Telefono,Email")] Medico medico)
    {
        if (id != medico.Id) return NotFound();

        if (!string.IsNullOrWhiteSpace(medico.Email))
        {
            bool emailExiste = await _context.Medicos
                .AnyAsync(m => m.Email == medico.Email && m.Id != medico.Id);
            if (emailExiste)
                ModelState.AddModelError("Email", "El correo electronico ya esta registrado por otro medico.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(medico);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MedicoExiste(medico.Id))
                    return NotFound();
                else
                    throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(medico);
    }

    // GET: MEDICOS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var medico = await _context.Medicos.FirstOrDefaultAsync(m => m.Id == id);
        if (medico == null) return NotFound();
        return View(medico);
    }

    // POST: MEDICOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var medico = await _context.Medicos.FindAsync(id);
        if (medico != null)
            _context.Medicos.Remove(medico);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool MedicoExiste(int? id)
    {
        return _context.Medicos.Any(e => e.Id == id);
    }
}
