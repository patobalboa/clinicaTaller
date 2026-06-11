
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering; // Necesario para SelectList (listas desplegables)
using Microsoft.EntityFrameworkCore;
using clinicaApp3.Models;

/// <summary>
/// CONTROLADOR DE CITAS
/// ============================================================
/// Gestiona el CRUD de citas médicas.
/// Una cita relaciona: Paciente + Médico + Especialidad.
/// 
/// SelectList: usamos SelectList para poblar los dropdowns (combos)
/// de los formularios. Permite mostrar texto legible (Nombre)
/// mientras guarda solo el Id en la base de datos.
/// ============================================================
/// </summary>
public class CitasController : Controller
{
    private readonly ClinicaMedicaContext _context;
    private const int RegistrosPorPagina = 5;

    public CitasController(ClinicaMedicaContext context)
    {
        _context = context;
    }

    // GET: CITAS - Listado paginado con datos relacionados
    /// <summary>
    /// Muestra las citas paginadas. Usamos .Include() para cargar
    /// los datos relacionados de Paciente, Médico y Especialidad.
    /// Sin .Include(), las propiedades de navegación serían null.
    /// </summary>
    public async Task<IActionResult> Index(int pagina = 1)
    {
        int totalRegistros = await _context.Citas.CountAsync();
        int totalPaginas = (int)Math.Ceiling((double)totalRegistros / RegistrosPorPagina);

        if (pagina < 1) pagina = 1;
        if (pagina > totalPaginas && totalPaginas > 0) pagina = totalPaginas;

        // .Include(): carga los datos de la tabla relacionada en una sola consulta.
        // Sin esto, cita.Paciente.Nombre daría un NullReferenceException.
        var citas = await _context.Citas
            .Include(c => c.Paciente)
            .Include(c => c.Medico)
            .Include(c => c.Especialidad)
            .OrderByDescending(c => c.FechaHora)
            .Skip((pagina - 1) * RegistrosPorPagina)
            .Take(RegistrosPorPagina)
            .ToListAsync();

        ViewBag.PaginaActual = pagina;
        ViewBag.TotalPaginas = totalPaginas;
        ViewBag.TotalRegistros = totalRegistros;

        return View(citas);
    }

    // GET: CITAS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        // Incluimos los datos relacionados para mostrarlos en la vista de detalles.
        var cita = await _context.Citas
            .Include(c => c.Paciente)
            .Include(c => c.Medico)
            .Include(c => c.Especialidad)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (cita == null) return NotFound();

        return View(cita);
    }

    // GET: CITAS/Create
    /// <summary>
    /// Prepara el formulario de creación con los SelectList para los dropdowns.
    /// ViewBag.PacienteId: lista de pacientes para el combo desplegable.
    /// SelectList(lista, valorCampo, textoCampo): 
    ///   - lista: los objetos a mostrar
    ///   - valorCampo: qué campo se guardará en la BD (el Id)
    ///   - textoCampo: qué texto verá el usuario
    /// </summary>
    public async Task<IActionResult> Create()
    {
        // Cargamos las listas para los combos del formulario.
        ViewBag.PacienteId = new SelectList(
            await _context.Pacientes.OrderBy(p => p.Apellido).ToListAsync(),
            "Id",
            "Apellido");

        ViewBag.MedicoId = new SelectList(
            await _context.Medicos.OrderBy(m => m.Apellido).ToListAsync(),
            "Id",
            "Apellido");

        ViewBag.EspecialidadId = new SelectList(
            await _context.Especialidads.OrderBy(e => e.Descripcion).ToListAsync(),
            "Id",
            "Descripcion");

        return View();
    }

    // POST: CITAS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,PacienteId,MedicoId,EspecialidadId,FechaHora,Estado")] Cita cita)
    {
        // Validación: la cita no puede ser en el pasado.
        if (cita.FechaHora < DateTime.Now)
        {
            ModelState.AddModelError("FechaHora", "La fecha y hora de la cita no puede ser en el pasado.");
        }

        if (ModelState.IsValid)
        {
            _context.Add(cita);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Si hay errores, recargamos los SelectList para que el formulario funcione.
        ViewBag.PacienteId = new SelectList(await _context.Pacientes.ToListAsync(), "Id", "Apellido", cita.PacienteId);
        ViewBag.MedicoId = new SelectList(await _context.Medicos.ToListAsync(), "Id", "Apellido", cita.MedicoId);
        ViewBag.EspecialidadId = new SelectList(await _context.Especialidads.ToListAsync(), "Id", "Descripcion", cita.EspecialidadId);
        return View(cita);
    }

    // GET: CITAS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var cita = await _context.Citas.FindAsync(id);
        if (cita == null) return NotFound();

        // Recargamos los SelectList; el cuarto parámetro preselecciona el valor actual.
        ViewBag.PacienteId = new SelectList(await _context.Pacientes.ToListAsync(), "Id", "Apellido", cita.PacienteId);
        ViewBag.MedicoId = new SelectList(await _context.Medicos.ToListAsync(), "Id", "Apellido", cita.MedicoId);
        ViewBag.EspecialidadId = new SelectList(await _context.Especialidads.ToListAsync(), "Id", "Descripcion", cita.EspecialidadId);
        return View(cita);
    }

    // POST: CITAS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,PacienteId,MedicoId,EspecialidadId,FechaHora,Estado")] Cita cita)
    {
        if (id != cita.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(cita);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CitaExiste(cita.Id))
                    return NotFound();
                else
                    throw;
            }
            return RedirectToAction(nameof(Index));
        }

        ViewBag.PacienteId = new SelectList(await _context.Pacientes.ToListAsync(), "Id", "Apellido", cita.PacienteId);
        ViewBag.MedicoId = new SelectList(await _context.Medicos.ToListAsync(), "Id", "Apellido", cita.MedicoId);
        ViewBag.EspecialidadId = new SelectList(await _context.Especialidads.ToListAsync(), "Id", "Descripcion", cita.EspecialidadId);
        return View(cita);
    }

    // GET: CITAS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var cita = await _context.Citas
            .Include(c => c.Paciente)
            .Include(c => c.Medico)
            .Include(c => c.Especialidad)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (cita == null) return NotFound();

        return View(cita);
    }

    // POST: CITAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var cita = await _context.Citas.FindAsync(id);
        if (cita != null)
        {
            _context.Citas.Remove(cita);
        }
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CitaExiste(int? id)
    {
        return _context.Citas.Any(e => e.Id == id);
    }
}

