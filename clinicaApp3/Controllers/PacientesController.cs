
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using clinicaApp3.Models;

public class PacientesController : Controller
{
    private readonly ClinicaMedicaContext _context;

    public PacientesController(ClinicaMedicaContext context)
    {
        _context = context;
    }

    // GET: PACIENTES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Pacientes.ToListAsync());
    }

    // GET: PACIENTES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var paciente = await _context.Pacientes
            .FirstOrDefaultAsync(m => m.Id == id);
        if (paciente == null)
        {
            return NotFound();
        }

        return View(paciente);
    }

    // GET: PACIENTES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: PACIENTES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Nombre,Apellido,FechaNacimiento,Telefono,Email,Direccion,Foto")] Paciente paciente, IFormFile? fotoArchivo)
    {

        if (!string.IsNullOrWhiteSpace(paciente.Nombre) && !string.IsNullOrWhiteSpace(paciente.Apellido))
        {
            paciente.Nombre = char.ToUpper(paciente.Nombre[0]) + paciente.Nombre.Substring(1).ToLower();
            paciente.Apellido = char.ToUpper(paciente.Apellido[0]) + paciente.Apellido.Substring(1).ToLower();
        }

        if (!string.IsNullOrWhiteSpace(paciente.Email))
        {
            bool emailExists = await _context.Pacientes.AnyAsync(p => p.Email == paciente.Email);
            bool arrobaExists = paciente.Email.Contains("@");
            bool puntoExists = paciente.Email.Contains(".");

            if (emailExists)
            {
                ModelState.AddModelError("Email", "El correo electrónico ya está registrado.");
            }
            else if (!arrobaExists || !puntoExists)
            {
                ModelState.AddModelError("Email", "El correo electrónico no es válido.");
            }
        }

        if (fotoArchivo != null && fotoArchivo.Length > 0)
        {
            string[] extensionAllow = { ".jpg", ".jpeg", ".png" };  // Para validar las extensiones permitidas
            string extension = Path.GetExtension(fotoArchivo.FileName).ToLower();

            if (!extensionAllow.Contains(extension)) // Para validar que el archivo sea una imagen con extensión permitida
            {
                ModelState.AddModelError("Foto", "El archivo debe ser una imagen con extensión .jpg, .jpeg o .png.");
            }

            if(fotoArchivo.Length > 2 * 1024 * 1024) // Para validar el tamaño máximo permitido (2 MB)
            {
                ModelState.AddModelError("Foto", "El archivo no debe exceder los 2 MB.");
            }
        }         
            

        if (ModelState.IsValid)
        {
            if(fotoArchivo != null && fotoArchivo.Length > 0)
            {
                string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                if(!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string extension = Path.GetExtension(fotoArchivo.FileName).ToLower();
                string nombreArchivo = $"{Guid.NewGuid()}{extension}";
                string filePath = Path.Combine(uploadsFolder, nombreArchivo);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await fotoArchivo.CopyToAsync(fileStream);
                }

                paciente.Foto = $"/uploads/{nombreArchivo}";
            }
        
        _context.Add(paciente);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(paciente);
    }
    

    // GET: PACIENTES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var paciente = await _context.Pacientes.FindAsync(id);
        if (paciente == null)
        {
            return NotFound();
        }
        return View(paciente);
    }

    // POST: PACIENTES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Nombre,Apellido,FechaNacimiento,Telefono,Email,Direccion,Foto")] Paciente paciente)
    {
        if (id != paciente.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(paciente);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PacienteExists(paciente.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(paciente);
    }

    // GET: PACIENTES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var paciente = await _context.Pacientes
            .FirstOrDefaultAsync(m => m.Id == id);
        if (paciente == null)
        {
            return NotFound();
        }

        return View(paciente);
    }

    // POST: PACIENTES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var paciente = await _context.Pacientes.FindAsync(id);
        if (paciente != null)
        {
            _context.Pacientes.Remove(paciente);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool PacienteExists(int? id)
    {
        return _context.Pacientes.Any(e => e.Id == id);
    }
}
