
// ============================================================
// USINGS: Importamos las librerías que necesitamos usar.
// Cada "using" le dice al compilador dónde encontrar las clases.
// ============================================================
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using clinicaApp3.Models;
using ClosedXML.Excel;          // Para generar archivos Excel (.xlsx)
using QuestPDF.Fluent;          // Para generar archivos PDF
using QuestPDF.Helpers;         // Colores, tamaños de página, etc.
using QuestPDF.Infrastructure;  // Interfaz IDocument para QuestPDF

/// <summary>
/// CONTROLADOR DE PACIENTES
/// ============================================================
/// El controlador es el "intermediario" entre la Vista y el Modelo.
/// Flujo MVC: Usuario hace clic → Controlador recibe la petición
///            → Consulta la Base de Datos (vía DbContext)
///            → Envía datos a la Vista → Vista muestra el resultado.
/// ============================================================
/// </summary>
public class PacientesController : Controller
{
    // El contexto de EF Core: es nuestra "puerta de entrada" a la base de datos.
    // Mediante inyección de dependencias, ASP.NET nos lo entrega automáticamente.
    private readonly ClinicaMedicaContext _context;

    // CONSTANTE: cuántos registros mostramos por página.
    // Si quieres mostrar más o menos, solo cambia este número.
    private const int RegistrosPorPagina = 5;

    /// <summary>
    /// Constructor: ASP.NET inyecta el contexto automáticamente.
    /// Analogía: es como recibir las llaves de la oficina al comenzar el turno.
    /// </summary>
    public PacientesController(ClinicaMedicaContext context)
    {
        _context = context;
    }

    // ============================================================
    // INDEX - Listar pacientes con PAGINACIÓN
    // ============================================================
    /// <summary>
    /// Muestra la lista de pacientes con paginación usando Skip/Take.
    /// 
    /// ¿Qué es Skip/Take?
    /// - Skip(n): "salta" los primeros n registros
    /// - Take(n): "toma" solo n registros
    /// 
    /// Ejemplo: página 2 con 5 registros/página
    ///   Skip(5).Take(5) → registros 6 al 10
    /// 
    /// Analogía: como pasar páginas de un libro: saltas las páginas
    /// anteriores y lees solo la página actual.
    /// </summary>
    public async Task<IActionResult> Index(int pagina = 1)
    {
        // Calculamos el total de pacientes para saber cuántas páginas habrá.
        int totalRegistros = await _context.Pacientes.CountAsync();

        // Math.Ceiling redondea hacia arriba: si hay 11 registros y 5 por página
        // → 11/5 = 2.2 → redondeamos a 3 páginas.
        int totalPaginas = (int)Math.Ceiling((double)totalRegistros / RegistrosPorPagina);

        // Nos aseguramos de que la página sea un valor válido (entre 1 y totalPaginas).
        if (pagina < 1) pagina = 1;
        if (pagina > totalPaginas && totalPaginas > 0) pagina = totalPaginas;

        // Skip((pagina - 1) * RegistrosPorPagina): calcula cuántos registros saltar.
        // Take(RegistrosPorPagina): toma solo los de la página actual.
        // OrderBy es importante para que la paginación sea consistente.
        var pacientes = await _context.Pacientes
            .OrderBy(p => p.Apellido)
            .Skip((pagina - 1) * RegistrosPorPagina)
            .Take(RegistrosPorPagina)
            .ToListAsync();

        // ViewBag permite pasar datos extras a la vista sin crear un ViewModel.
        // La vista los leerá como: @ViewBag.PaginaActual
        ViewBag.PaginaActual = pagina;
        ViewBag.TotalPaginas = totalPaginas;
        ViewBag.TotalRegistros = totalRegistros;

        return View(pacientes);
    }

    // ============================================================
    // DETAILS - Ver detalle de un paciente
    // ============================================================
    /// <summary>
    /// Muestra los detalles completos de un paciente específico.
    /// Recibe el id por la URL: /Pacientes/Details/5
    /// </summary>
    public async Task<IActionResult> Details(int? id)
    {
        // Si no se envió id, retornamos 404 (No encontrado).
        if (id == null)
        {
            return NotFound();
        }

        // FirstOrDefaultAsync: busca el PRIMER paciente con ese id.
        // Si no existe, retorna null (no lanza excepción).
        var paciente = await _context.Pacientes
            .FirstOrDefaultAsync(m => m.Id == id);

        if (paciente == null)
        {
            return NotFound();
        }

        return View(paciente);
    }

    // ============================================================
    // CREATE GET - Mostrar formulario vacío
    // ============================================================
    /// <summary>
    /// Muestra el formulario para crear un nuevo paciente (vacío).
    /// Este método solo responde a peticiones GET (abrir la página).
    /// </summary>
    public IActionResult Create()
    {
        return View();
    }

    // ============================================================
    // CREATE POST - Guardar nuevo paciente
    // ============================================================
    /// <summary>
    /// Recibe los datos del formulario y guarda el nuevo paciente.
    /// 
    /// [HttpPost]: este método solo responde cuando el usuario envía el formulario.
    /// [ValidateAntiForgeryToken]: protege contra ataques CSRF (falsificación de peticiones).
    /// [Bind(...)]: solo acepta los campos especificados (evita "overposting").
    /// 
    /// IFormFile: es la interfaz que representa un ARCHIVO subido por el usuario.
    /// ¿Por qué IFormFile? Porque nos permite:
    ///   - Saber el nombre del archivo
    ///   - Saber el tamaño en bytes
    ///   - Leer su contenido y copiarlo a disco
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Id,Nombre,Apellido,FechaNacimiento,Telefono,Email,Direccion,Foto")] Paciente paciente,
        IFormFile? fotoArchivo)
    {
        // Capitalizamos nombre y apellido antes de guardar.
        if (!string.IsNullOrWhiteSpace(paciente.Nombre) && !string.IsNullOrWhiteSpace(paciente.Apellido))
        {
            paciente.Nombre = char.ToUpper(paciente.Nombre[0]) + paciente.Nombre.Substring(1).ToLower();
            paciente.Apellido = char.ToUpper(paciente.Apellido[0]) + paciente.Apellido.Substring(1).ToLower();
        }

        // Verificamos si el correo ya existe en la base de datos.
        // AnyAsync devuelve true si encuentra al menos un registro que cumpla la condición.
        if (!string.IsNullOrWhiteSpace(paciente.Email))
        {
            bool emailExiste = await _context.Pacientes.AnyAsync(p => p.Email == paciente.Email);
            if (emailExiste)
            {
                // ModelState.AddModelError agrega un mensaje de error para un campo específico.
                // La vista lo mostrará junto al campo "Email" gracias a asp-validation-for.
                ModelState.AddModelError("Email", "El correo electrónico ya está registrado.");
            }
        }

        // Validaciones del archivo de foto.
        if (fotoArchivo != null && fotoArchivo.Length > 0)
        {
            string[] extensionesPermitidas = { ".jpg", ".jpeg", ".png" };
            string extension = Path.GetExtension(fotoArchivo.FileName).ToLower();

            if (!extensionesPermitidas.Contains(extension))
            {
                ModelState.AddModelError("Foto", "Solo se permiten imágenes .jpg, .jpeg o .png.");
            }

            // 2 * 1024 * 1024 = 2 MB en bytes (2 megabytes)
            if (fotoArchivo.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("Foto", "La imagen no puede superar los 2 MB.");
            }
        }

        // ModelState.IsValid: revisa que TODOS los campos cumplan sus DataAnnotations.
        // Si alguna validación falla, IsValid = false y no guardamos.
        if (ModelState.IsValid)
        {
            // Procesamos la imagen solo si se envió un archivo válido.
            if (fotoArchivo != null && fotoArchivo.Length > 0)
            {
                // Obtenemos la ruta de la carpeta "wwwroot/uploads" del servidor.
                string carpetaUploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

                // Creamos la carpeta si no existe.
                if (!Directory.Exists(carpetaUploads))
                {
                    Directory.CreateDirectory(carpetaUploads);
                }

                // GUID: Globally Unique Identifier (Identificador Único Global).
                // ¿Por qué usamos Guid? Para evitar que dos archivos tengan el mismo nombre.
                // Ejemplo: "a3f2c1d4-5678-90ab-cdef-1234567890ab.jpg"
                // Si dos pacientes suben "foto.jpg", los GUIDs aseguran nombres únicos.
                string extension = Path.GetExtension(fotoArchivo.FileName).ToLower();
                string nombreArchivo = $"{Guid.NewGuid()}{extension}";
                string rutaCompleta = Path.Combine(carpetaUploads, nombreArchivo);

                // Copiamos el archivo al disco del servidor de forma asíncrona.
                // "using" asegura que el FileStream se cierre aunque ocurra un error.
                using (var streamArchivo = new FileStream(rutaCompleta, FileMode.Create))
                {
                    await fotoArchivo.CopyToAsync(streamArchivo);
                }

                // IMPORTANTE: guardamos solo la RUTA relativa en la BD, no la imagen.
                // ¿Por qué la ruta y no la imagen?
                //   - Las imágenes en BD hacen la BD muy pesada (cientos de MB).
                //   - Las rutas son solo texto (pocos bytes).
                //   - El navegador puede cargar la imagen directamente desde el servidor.
                paciente.Foto = $"/uploads/{nombreArchivo}";
            }

            _context.Add(paciente);
            await _context.SaveChangesAsync();

            // Redirigimos al Index después de guardar exitosamente.
            return RedirectToAction(nameof(Index));
        }

        // Si hay errores de validación, volvemos a mostrar el formulario con los errores.
        return View(paciente);
    }

    // ============================================================
    // EDIT GET - Mostrar formulario con datos existentes
    // ============================================================
    /// <summary>
    /// Carga el formulario de edición con los datos actuales del paciente.
    /// </summary>
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var paciente = await _context.Pacientes.FindAsync(id);
        if (paciente == null) return NotFound();

        return View(paciente);
    }

    // ============================================================
    // EDIT POST - Guardar cambios del paciente
    // ============================================================
    /// <summary>
    /// Guarda los cambios editados del paciente.
    /// Maneja también el reemplazo opcional de la foto.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("Id,Nombre,Apellido,FechaNacimiento,Telefono,Email,Direccion,Foto")] Paciente paciente,
        IFormFile? fotoArchivo)
    {
        if (id != paciente.Id) return NotFound();

        // Verificamos email duplicado, excluyendo al propio paciente.
        if (!string.IsNullOrWhiteSpace(paciente.Email))
        {
            bool emailExiste = await _context.Pacientes
                .AnyAsync(p => p.Email == paciente.Email && p.Id != paciente.Id);
            if (emailExiste)
            {
                ModelState.AddModelError("Email", "El correo electrónico ya está registrado por otro paciente.");
            }
        }

        // Validación del nuevo archivo de foto (si se subió uno).
        if (fotoArchivo != null && fotoArchivo.Length > 0)
        {
            string[] extensionesPermitidas = { ".jpg", ".jpeg", ".png" };
            string ext = Path.GetExtension(fotoArchivo.FileName).ToLower();
            if (!extensionesPermitidas.Contains(ext))
                ModelState.AddModelError("Foto", "Solo se permiten imágenes .jpg, .jpeg o .png.");
            if (fotoArchivo.Length > 2 * 1024 * 1024)
                ModelState.AddModelError("Foto", "La imagen no puede superar los 2 MB.");
        }

        if (ModelState.IsValid)
        {
            // Si se subió una nueva foto, la reemplazamos.
            if (fotoArchivo != null && fotoArchivo.Length > 0)
            {
                string carpetaUploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                if (!Directory.Exists(carpetaUploads)) Directory.CreateDirectory(carpetaUploads);

                string extension = Path.GetExtension(fotoArchivo.FileName).ToLower();
                string nombreArchivo = $"{Guid.NewGuid()}{extension}";
                string rutaCompleta = Path.Combine(carpetaUploads, nombreArchivo);

                using (var streamArchivo = new FileStream(rutaCompleta, FileMode.Create))
                {
                    await fotoArchivo.CopyToAsync(streamArchivo);
                }
                paciente.Foto = $"/uploads/{nombreArchivo}";
            }

            try
            {
                // _context.Update marca la entidad como "modificada".
                // SaveChangesAsync ejecuta el UPDATE en la base de datos.
                _context.Update(paciente);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // DbUpdateConcurrencyException ocurre cuando dos usuarios editan
                // el mismo registro al mismo tiempo.
                if (!PacienteExiste(paciente.Id))
                    return NotFound();
                else
                    throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(paciente);
    }

    // ============================================================
    // DELETE GET - Confirmar eliminación
    // ============================================================
    /// <summary>
    /// Muestra la pantalla de confirmación antes de eliminar.
    /// Es una buena práctica pedir confirmación antes de borrar datos.
    /// </summary>
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var paciente = await _context.Pacientes.FirstOrDefaultAsync(m => m.Id == id);
        if (paciente == null) return NotFound();

        return View(paciente);
    }

    // ============================================================
    // DELETE POST - Ejecutar eliminación
    // ============================================================
    /// <summary>
    /// Elimina definitivamente el paciente de la base de datos.
    /// [ActionName("Delete")] permite que este POST comparta la URL con el GET de Delete.
    /// </summary>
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

    // ============================================================
    // EXPORTAR EXCEL - Genera y descarga un archivo .xlsx
    // ============================================================
    /// <summary>
    /// Exporta la lista completa de pacientes a un archivo Excel.
    /// Usamos la librería ClosedXML para crear el archivo.
    /// 
    /// ¿Por qué exportar a Excel?
    /// Los médicos y administradores necesitan analizar datos fuera del sistema:
    /// hacer cálculos, imprimir listas, compartir con otros.
    /// </summary>
    public async Task<IActionResult> ExportarExcel()
    {
        // Obtenemos todos los pacientes de la base de datos.
        var pacientes = await _context.Pacientes.OrderBy(p => p.Apellido).ToListAsync();

        // XLWorkbook: representa un archivo de Excel completo.
        // Analogía: es como crear un nuevo archivo en Microsoft Excel.
        using var libro = new XLWorkbook();

        // AddWorksheet: agrega una hoja al libro (como las pestañas de Excel).
        var hoja = libro.AddWorksheet("Pacientes");

        // --- Encabezados de la tabla ---
        // Definimos los títulos de cada columna.
        hoja.Cell(1, 1).Value = "ID";
        hoja.Cell(1, 2).Value = "Nombre";
        hoja.Cell(1, 3).Value = "Apellido";
        hoja.Cell(1, 4).Value = "Fecha Nacimiento";
        hoja.Cell(1, 5).Value = "Teléfono";
        hoja.Cell(1, 6).Value = "Email";
        hoja.Cell(1, 7).Value = "Dirección";

        // Aplicamos estilo a la fila de encabezados: negrita y fondo azul.
        var encabezado = hoja.Range(1, 1, 1, 7);
        encabezado.Style.Font.Bold = true;
        encabezado.Style.Fill.BackgroundColor = XLColor.SteelBlue;
        encabezado.Style.Font.FontColor = XLColor.White;

        // --- Llenado de datos ---
        // Recorremos cada paciente y lo escribimos en la fila correspondiente.
        int fila = 2;
        foreach (var p in pacientes)
        {
            hoja.Cell(fila, 1).Value = p.Id;
            hoja.Cell(fila, 2).Value = p.Nombre;
            hoja.Cell(fila, 3).Value = p.Apellido;
            // TryFormat: convierte DateOnly a texto. Si es null, muestra cadena vacía.
            hoja.Cell(fila, 4).Value = p.FechaNacimiento?.ToString("dd/MM/yyyy") ?? "";
            hoja.Cell(fila, 5).Value = p.Telefono ?? "";
            hoja.Cell(fila, 6).Value = p.Email ?? "";
            hoja.Cell(fila, 7).Value = p.Direccion ?? "";
            fila++;
        }

        // Ajustamos el ancho de las columnas automáticamente al contenido.
        hoja.Columns().AdjustToContents();

        // Guardamos el archivo en un MemoryStream (en memoria, no en disco).
        // Después lo enviamos directamente al navegador del usuario.
        using var stream = new MemoryStream();
        libro.SaveAs(stream);
        stream.Seek(0, SeekOrigin.Begin);

        // File(): devuelve el archivo al navegador para que lo descargue.
        // "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" = tipo MIME de Excel.
        string nombreArchivo = $"Pacientes_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
        return File(stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            nombreArchivo);
    }

    // ============================================================
    // EXPORTAR PDF - Genera y descarga un archivo .pdf
    // ============================================================
    /// <summary>
    /// Exporta la lista de pacientes a un archivo PDF usando QuestPDF.
    /// 
    /// QuestPDF usa un sistema de "Document → Page → Column → Table"
    /// para construir el documento de forma programática.
    /// Es como armar un documento con bloques de construcción.
    /// </summary>
    public async Task<IActionResult> ExportarPDF()
    {
        // Configuramos la licencia Community (gratuita para proyectos educativos/open source).
        QuestPDF.Settings.License = LicenseType.Community;

        var pacientes = await _context.Pacientes.OrderBy(p => p.Apellido).ToListAsync();

        // Document.Create: crea el documento PDF de forma fluida (Fluent API).
        var documento = Document.Create(contenedor =>
        {
            // Page: define una página del documento.
            contenedor.Page(pagina =>
            {
                // Configuración de página: tamaño A4 horizontal, márgenes de 1.5cm.
                pagina.Size(PageSizes.A4.Landscape());
                pagina.Margin(1.5f, Unit.Centimetre);

                // Header: encabezado que aparece en todas las páginas.
                pagina.Header().Column(col =>
                {
                    col.Item().Text("Clínica Médica - Lista de Pacientes")
                        .FontSize(18).Bold().FontColor(Colors.Blue.Darken2);
                    col.Item().Text($"Generado el: {DateTime.Now:dd/MM/yyyy HH:mm}")
                        .FontSize(10).FontColor(Colors.Grey.Darken1);
                    col.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Blue.Darken2);
                });

                // Content: contenido principal de la página.
                pagina.Content().PaddingTop(10).Table(tabla =>
                {
                    // Definimos el ancho relativo de cada columna.
                    tabla.ColumnsDefinition(cols =>
                    {
                        cols.RelativeColumn(1);  // ID
                        cols.RelativeColumn(3);  // Nombre
                        cols.RelativeColumn(3);  // Apellido
                        cols.RelativeColumn(2);  // Fecha Nac.
                        cols.RelativeColumn(2);  // Teléfono
                        cols.RelativeColumn(4);  // Email
                    });

                    // Header de la tabla con estilo.
                    tabla.Header(header =>
                    {
                        // Método local para crear celdas de encabezado con estilo uniforme.
                        void CeldaEncabezado(string texto) =>
                            header.Cell().Background(Colors.Blue.Darken2)
                                .Padding(5).Text(texto)
                                .FontColor(Colors.White).Bold().FontSize(10);

                        CeldaEncabezado("ID");
                        CeldaEncabezado("Nombre");
                        CeldaEncabezado("Apellido");
                        CeldaEncabezado("F. Nacimiento");
                        CeldaEncabezado("Teléfono");
                        CeldaEncabezado("Email");
                    });

                    // Filas de datos: alternamos color de fondo para mejor legibilidad.
                    bool filaAlterna = false;
                    foreach (var p in pacientes)
                    {
                        var colorFondo = filaAlterna ? Colors.Grey.Lighten4 : Colors.White;
                        filaAlterna = !filaAlterna;

                        // Método local para crear celdas de datos con estilo uniforme.
                        void CeldaDato(string texto) =>
                            tabla.Cell().Background(colorFondo)
                                .Padding(4).Text(texto).FontSize(9);

                        CeldaDato(p.Id.ToString());
                        CeldaDato(p.Nombre);
                        CeldaDato(p.Apellido);
                        CeldaDato(p.FechaNacimiento?.ToString("dd/MM/yyyy") ?? "—");
                        CeldaDato(p.Telefono ?? "—");
                        CeldaDato(p.Email ?? "—");
                    }
                });

                // Footer: pie de página con número de página.
                pagina.Footer().AlignCenter()
                    .Text(txt =>
                    {
                        txt.Span("Página ").FontSize(9);
                        txt.CurrentPageNumber().FontSize(9);
                        txt.Span(" de ").FontSize(9);
                        txt.TotalPages().FontSize(9);
                    });
            });
        });

        // GeneratePdf(): genera el PDF en memoria como arreglo de bytes.
        byte[] pdfBytes = documento.GeneratePdf();

        // Retornamos el PDF al navegador para que lo descargue.
        string nombreArchivo = $"Pacientes_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
        return File(pdfBytes, "application/pdf", nombreArchivo);
    }

    // ============================================================
    // MÉTODO PRIVADO: verificar existencia del paciente
    // ============================================================
    /// <summary>
    /// Verifica si un paciente con el id dado existe en la base de datos.
    /// Se usa para manejar excepciones de concurrencia en Edit.
    /// </summary>
    private bool PacienteExiste(int? id)
    {
        return _context.Pacientes.Any(e => e.Id == id);
    }
}
