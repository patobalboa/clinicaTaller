# ClinicaApp3 - Guia educativa de ASP.NET Core MVC

Proyecto academico para aprender a construir una aplicacion web con:

- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- CRUD generado mediante scaffolding
- DataAnnotations
- Carga de imagenes con `IFormFile`
- Paginacion con `Skip` y `Take`
- Exportacion a Excel con ClosedXML
- Exportacion a PDF con QuestPDF

> Esta guia comienza desde la creacion del proyecto. Los nombres de servidor,
> base de datos, contexto y modelos deben adaptarse a cada ejercicio.

---

## Indice

1. [Requisitos](#1-requisitos)
2. [Crear el proyecto MVC](#2-crear-el-proyecto-mvc)
3. [Instalar Entity Framework Core](#3-instalar-entity-framework-core)
4. [Crear los modelos desde una base existente](#4-crear-los-modelos-desde-una-base-existente)
5. [Mover la cadena de conexion a appsettings.json](#5-mover-la-cadena-de-conexion-a-appsettingsjson)
6. [Crear controladores y vistas con Entity Framework](#6-crear-controladores-y-vistas-con-entity-framework)
7. [DataAnnotations](#7-dataannotations)
8. [Relaciones entre entidades](#8-relaciones-entre-entidades)
9. [Subir imagenes con IFormFile](#9-subir-imagenes-con-iformfile)
10. [DateTime, Parse y TryParse](#10-datetime-parse-y-tryparse)
11. [Paginacion con Skip y Take](#11-paginacion-con-skip-y-take)
12. [Exportar a Excel con ClosedXML](#12-exportar-a-excel-con-closedxml)
13. [Exportar a PDF con QuestPDF](#13-exportar-a-pdf-con-questpdf)


---

## 1. Requisitos

Antes de comenzar se necesita:

- Visual Studio con la carga de trabajo **ASP.NET y desarrollo web**.
- SDK de .NET compatible con el proyecto.
- SQL Server Express o SQL Server Developer.
- SQL Server Management Studio (SSMS), recomendado para administrar la base.

Documentacion:

- [Introduccion a ASP.NET Core MVC](https://learn.microsoft.com/aspnet/core/mvc/overview)
- [Entity Framework Core](https://learn.microsoft.com/ef/core/)
- [Descargar SQL Server](https://www.microsoft.com/sql-server/sql-server-downloads)
- [Descargar SQL Server Management Studio](https://learn.microsoft.com/ssms/install/install)

---

## 2. Crear el proyecto MVC

En Visual Studio:

1. Seleccionar **Crear un proyecto**.
2. Elegir **Aplicacion web de ASP.NET Core (Modelo-Vista-Controlador)**.
3. Escribir el nombre del proyecto.
4. Seleccionar la version de .NET solicitada por el profesor.
5. Mantener habilitado HTTPS.
6. Crear el proyecto.

La estructura principal de MVC es:

```text
Models/       Clases que representan los datos.
Views/        Paginas Razor que generan el HTML.
Controllers/  Reciben peticiones y coordinan modelos y vistas.
wwwroot/      Archivos publicos: CSS, JavaScript e imagenes.
Program.cs    Configuracion y punto de inicio.
```

---

## 3. Instalar Entity Framework Core

Abrir en Visual Studio:

**Herramientas > Administrador de paquetes NuGet > Consola del Administrador de paquetes**

Ejecutar cada comando por separado:

```powershell
Install-Package Microsoft.EntityFrameworkCore.SqlServer
Install-Package Microsoft.EntityFrameworkCore.Tools
Install-Package Microsoft.EntityFrameworkCore.Design
```

### Para que sirve cada paquete

| Paquete | Proposito |
|---|---|
| `SqlServer` | Permite que EF Core se conecte a SQL Server. |
| `Tools` | Agrega comandos como `Scaffold-DbContext` en Package Manager. |
| `Design` | Entrega servicios usados por EF Core durante el desarrollo. |

Se recomienda instalar versiones compatibles con el `TargetFramework` del
proyecto. Por ejemplo, un proyecto .NET 10 normalmente usa EF Core 10.

Documentacion:

- [Proveedor de EF Core para SQL Server](https://learn.microsoft.com/ef/core/providers/sql-server/)
- [Herramientas de Package Manager Console](https://learn.microsoft.com/ef/core/cli/powershell)

---

## 4. Crear los modelos desde una base existente

Este enfoque se llama **Database First** o **ingenieria inversa**. EF Core lee
las tablas y crea:

- Una clase por cada entidad.
- Un `DbContext` para consultar y guardar datos.
- Claves primarias, claves foraneas y propiedades de navegacion.

### Opcion A: autenticacion de Windows

```powershell
Scaffold-DbContext "Server=.\SQLEXPRESS;Initial Catalog=tiendadb;Trusted_Connection=True;Encrypt=False;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Force
```

`Trusted_Connection=True` indica que SQL Server utilizara la cuenta de Windows
del estudiante. No se escriben usuario ni contrasena en la cadena.

### Opcion B: usuario y contrasena de SQL Server

```powershell
Scaffold-DbContext "Server=.\SQLEXPRESS;Initial Catalog=tiendadb;User Id=sa;Password=SU_CONTRASENA;Trusted_Connection=False;Encrypt=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Force
```

En esta opcion se usa `Trusted_Connection=False`, porque la autenticacion se
realiza con `User Id` y `Password`.

### Correcciones importantes al ejemplo de clases

- La instancia habitual es `.\SQLEXPRESS`, no `.\SQLXPRESS`.
- El comando correcto es `Scaffold-DbContext`, con guion.
- El parametro correcto es `-OutputDir Models`.
- `Encrypt=Fase` es un error; debe ser `Encrypt=False`.
- No se debe mezclar `User Id` y `Password` con `Trusted_Connection=True`.
- Nunca se debe publicar una contrasena real en GitHub o en el README.

### Cuidado con `-Force`

`-Force` permite reemplazar archivos generados anteriormente. Esto resulta util
cuando cambia la base de datos, pero tambien puede borrar modificaciones
manuales hechas en los modelos, incluidas las DataAnnotations.

Antes de volver a ejecutar scaffolding:

1. Guardar los cambios en Git.
2. Revisar que la base de datos este correcta.
3. Considerar clases de metadatos separadas para las validaciones.
4. Comparar los cambios generados antes de aceptarlos.

Documentacion:

- [Ingenieria inversa con Scaffold-DbContext](https://learn.microsoft.com/ef/core/managing-schemas/scaffolding/)
- [Cadenas de conexion de SQL Server](https://learn.microsoft.com/dotnet/framework/data/adonet/connection-string-syntax)

---

## 5. Mover la cadena de conexion a appsettings.json

El scaffolding puede escribir la cadena dentro del `DbContext`. Para centralizar
la configuracion, se agrega en `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Initial Catalog=tiendadb;Trusted_Connection=True;Encrypt=False;"
  }
}
```

Luego se registra el contexto en `Program.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using NombreDelProyecto.Models;

var builder = WebApplication.CreateBuilder(args);

// Registra los controladores y las vistas de MVC.
builder.Services.AddControllersWithViews();

// Registra el DbContext mediante inyeccion de dependencias.
// GetConnectionString busca "DefaultConnection" en appsettings.json.
builder.Services.AddDbContext<TiendabdContext>(opciones =>
    opciones.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));
```

El texto `DefaultConnection` debe ser exactamente igual en ambos archivos.
`DefaultConection`, con una sola `n`, seria un nombre diferente y provocaria
que la aplicacion no encontrara la cadena.

> Para un proyecto real, las contrasenas deben almacenarse con Secret Manager
> o variables de entorno, no dentro del repositorio.

Documentacion:

- [Cadenas de conexion en ASP.NET Core](https://learn.microsoft.com/aspnet/core/fundamentals/configuration/)
- [Secret Manager](https://learn.microsoft.com/aspnet/core/security/app-secrets)
- [Inyeccion de dependencias](https://learn.microsoft.com/aspnet/core/fundamentals/dependency-injection)

---

## 6. Crear controladores y vistas con Entity Framework

Visual Studio puede generar el CRUD inicial:

1. Compilar el proyecto.
2. Hacer clic derecho sobre la carpeta `Controllers`.
3. Seleccionar **Agregar > Nuevo elemento con scaffolding**.
4. Elegir **Controlador de MVC con vistas que usa Entity Framework**.
5. Seleccionar la clase del modelo, por ejemplo `Paciente`.
6. Seleccionar el contexto, por ejemplo `ClinicaMedicaContext`.
7. Mantener habilitada la generacion de vistas.
8. Presionar **Agregar**.

Normalmente se generan estas acciones y vistas:

| Accion | Funcion |
|---|---|
| `Index` | Lista los registros. |
| `Details` | Muestra un registro. |
| `Create` | Crea un registro. |
| `Edit` | Modifica un registro. |
| `Delete` | Elimina un registro. |

Documentacion:

- [Tutorial MVC con EF Core](https://learn.microsoft.com/aspnet/core/data/ef-mvc/)
- [Scaffolding en ASP.NET Core](https://learn.microsoft.com/aspnet/core/fundamentals/tools/dotnet-aspnet-codegenerator)

### Problema frecuente: plurales en ingles y espanol

El generador intenta pluralizar nombres, pero no siempre comprende palabras en
espanol. Puede crear nombres como:

```text
EspecialidadsController
TratamientoesController
Views/Especialidads/
Views/Tratamientoes/
```

Aunque suenen incorrectos, la aplicacion puede funcionar si todos los nombres
coinciden. MVC busca las vistas usando por convencion el nombre del controlador:

```text
PacientesController  -> Views/Pacientes/
MedicosController    -> Views/Medicos/
```

Si se cambia `EspecialidadsController` a `EspecialidadesController`, tambien se
debe cambiar:

1. El nombre del archivo del controlador.
2. El nombre de la clase.
3. La carpeta a `Views/Especialidades`.
4. Enlaces con `asp-controller="Especialidades"`.
5. Redirecciones o rutas que usen el nombre anterior.

Despues se debe compilar y probar todas las opciones del menu. Cambiar solamente
la carpeta de vistas suele producir el error **The view 'Index' was not found**.

---

## 7. DataAnnotations

Las DataAnnotations son atributos que describen reglas de validacion y textos
para formularios.

```csharp
using System.ComponentModel.DataAnnotations;

public partial class Paciente
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, MinimumLength = 2,
        ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    [Display(Name = "Nombre del paciente")]
    public string Nombre { get; set; } = null!;

    [EmailAddress(ErrorMessage = "Ingrese un correo valido.")]
    [Display(Name = "Correo electronico")]
    public string? Email { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Fecha de nacimiento")]
    public DateOnly? FechaNacimiento { get; set; }
}
```

En un metodo `POST`, `ModelState.IsValid` comprueba esas reglas:

```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(Paciente paciente)
{
    // Solo se guarda cuando el modelo cumple todas sus validaciones.
    if (ModelState.IsValid)
    {
        _context.Add(paciente);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // Si hay errores se muestra nuevamente el formulario y sus mensajes.
    return View(paciente);
}
```

> En Database First, agregar anotaciones directamente es sencillo, pero
> `Scaffold-DbContext -Force` puede borrarlas. Para proyectos que se regeneran
> con frecuencia conviene estudiar clases parciales y `MetadataType`.

Documentacion:

- [Validacion de modelos en ASP.NET Core MVC](https://learn.microsoft.com/aspnet/core/mvc/models/validation)
- [DataAnnotations](https://learn.microsoft.com/dotnet/api/system.componentmodel.dataannotations)

---

## 8. Relaciones entre entidades

Una **clave foranea** guarda el identificador de otra entidad:

```csharp
public int PacienteId { get; set; }       // Clave foranea.
public virtual Paciente Paciente { get; set; } = null!; // Navegacion.
```

La propiedad de navegacion permite acceder al objeto relacionado:

```csharp
var citas = await _context.Citas
    .Include(cita => cita.Paciente)
    .ToListAsync();
```

`ICollection<T>` representa una relacion de uno a muchos:

```csharp
// Un paciente puede tener muchas citas.
public virtual ICollection<Cita> Citas { get; set; } = new List<Cita>();
```

Documentacion:

- [Relaciones en EF Core](https://learn.microsoft.com/ef/core/modeling/relationships)
- [Carga de datos relacionados](https://learn.microsoft.com/ef/core/querying/related-data/)

---

## 9. Subir imagenes con IFormFile

`IFormFile` representa un archivo enviado desde un formulario HTML. No es la
ruta definitiva ni el contenido almacenado en la base de datos: es el archivo
temporal recibido por la aplicacion.

La vista debe usar `multipart/form-data`:

```html
<form asp-action="Create" method="post" enctype="multipart/form-data">
    <input type="file" name="fotoArchivo" accept=".jpg,.jpeg,.png" />
    <button type="submit">Guardar</button>
</form>
```

Ejemplo sencillo en el controlador:

```csharp
public async Task<IActionResult> Create(
    Paciente paciente,
    IFormFile? fotoArchivo)
{
    if (fotoArchivo != null && fotoArchivo.Length > 0)
    {
        // Conserva la extension y crea un nombre unico.
        string extension = Path.GetExtension(fotoArchivo.FileName);
        string nombreUnico = $"{Guid.NewGuid()}{extension}";

        string carpeta = Path.Combine(
            Directory.GetCurrentDirectory(), "wwwroot", "uploads");

        Directory.CreateDirectory(carpeta);
        string rutaFisica = Path.Combine(carpeta, nombreUnico);

        // CopyToAsync copia el archivo recibido al servidor sin bloquear
        // innecesariamente el hilo de la peticion.
        await using var flujo = new FileStream(rutaFisica, FileMode.Create);
        await fotoArchivo.CopyToAsync(flujo);

        // La base guarda solo una ruta corta. La imagen queda en wwwroot.
        paciente.Foto = $"/uploads/{nombreUnico}";
    }

    if (ModelState.IsValid)
    {
        _context.Add(paciente);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    return View(paciente);
}
```

### Por que se usa Guid

Dos usuarios pueden subir archivos llamados `foto.jpg`. `Guid.NewGuid()` crea
un identificador practicamente unico y evita que un archivo reemplace a otro.

### Por que se guarda la ruta

Guardar `/uploads/archivo.jpg` mantiene la base de datos mas liviana. El archivo
real se sirve desde `wwwroot/uploads`. En un sistema real tambien se deben
validar extension, tipo MIME, tamano y contenido, porque `FileName` no es una
fuente confiable.

Documentacion:

- [Carga de archivos en ASP.NET Core](https://learn.microsoft.com/aspnet/core/mvc/models/file-uploads)
- [Guid](https://learn.microsoft.com/dotnet/api/system.guid)

---

## 10. DateTime, Parse y TryParse

`DateTime` representa una fecha y una hora:

```csharp
DateTime fechaActual = DateTime.Now;
```

`Parse` convierte texto y lanza una excepcion si el formato es incorrecto:

```csharp
DateTime fecha = DateTime.Parse("2026-06-11");
```

`TryParse` intenta convertir sin detener la aplicacion:

```csharp
if (DateTime.TryParse(textoFecha, out DateTime fecha))
{
    // La conversion fue correcta y "fecha" contiene el resultado.
}
else
{
    // El texto no tenia un formato de fecha valido.
}
```

Para formularios MVC es preferible recibir una propiedad `DateTime`,
`DateOnly` o nullable en el modelo y dejar que el model binding realice la
conversion y agregue errores a `ModelState`.

Documentacion:

- [DateTime.Parse](https://learn.microsoft.com/dotnet/api/system.datetime.parse)
- [DateTime.TryParse](https://learn.microsoft.com/dotnet/api/system.datetime.tryparse)
- [Model binding en ASP.NET Core MVC](https://learn.microsoft.com/aspnet/core/mvc/models/model-binding)

---

## 11. Paginacion con Skip y Take

La paginacion evita cargar miles de filas en una sola peticion.

```csharp
public async Task<IActionResult> Index(int pagina = 1)
{
    const int registrosPorPagina = 5;

    // Evita paginas cero o negativas.
    if (pagina < 1)
    {
        pagina = 1;
    }

    int totalRegistros = await _context.Pacientes.CountAsync();
    int totalPaginas = (int)Math.Ceiling(
        totalRegistros / (double)registrosPorPagina);

    // OrderBy produce un orden estable antes de dividir los resultados.
    var pacientes = await _context.Pacientes
        .AsNoTracking()
        .OrderBy(paciente => paciente.Apellido)
        .Skip((pagina - 1) * registrosPorPagina)
        .Take(registrosPorPagina)
        .ToListAsync();

    ViewBag.PaginaActual = pagina;
    ViewBag.TotalPaginas = totalPaginas;

    return View(pacientes);
}
```

- `Skip` salta los registros de paginas anteriores.
- `Take` limita cuantos registros se recuperan.
- `OrderBy` evita resultados inconsistentes entre paginas.
- `AsNoTracking` es apropiado cuando los datos solo se muestran.

Documentacion:

- [Skip](https://learn.microsoft.com/dotnet/api/system.linq.queryable.skip)
- [Take](https://learn.microsoft.com/dotnet/api/system.linq.queryable.take)
- [Consultas asincronas en EF Core](https://learn.microsoft.com/ef/core/miscellaneous/async)

---

## 12. Exportar a Excel con ClosedXML

Instalacion:

```powershell
Install-Package ClosedXML
```

Ejemplo:

```csharp
public async Task<IActionResult> ExportarExcel()
{
    var pacientes = await _context.Pacientes
        .AsNoTracking()
        .OrderBy(paciente => paciente.Apellido)
        .ToListAsync();

    using var libro = new XLWorkbook();
    var hoja = libro.Worksheets.Add("Pacientes");

    // La primera fila contiene los encabezados.
    hoja.Cell(1, 1).Value = "Nombre";
    hoja.Cell(1, 2).Value = "Apellido";
    hoja.Cell(1, 3).Value = "Correo";

    for (int indice = 0; indice < pacientes.Count; indice++)
    {
        int fila = indice + 2;
        hoja.Cell(fila, 1).Value = pacientes[indice].Nombre;
        hoja.Cell(fila, 2).Value = pacientes[indice].Apellido;
        hoja.Cell(fila, 3).Value = pacientes[indice].Email ?? "";
    }

    using var flujo = new MemoryStream();
    libro.SaveAs(flujo);

    return File(
        flujo.ToArray(),
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        "pacientes.xlsx");
}
```

`MemoryStream` permite construir el archivo en memoria y enviarlo al navegador
sin crear un archivo temporal en el disco del servidor.

Documentacion:

- [ClosedXML](https://docs.closedxml.io/)
- [Repositorio oficial de ClosedXML](https://github.com/ClosedXML/ClosedXML)

---

## 13. Exportar a PDF con QuestPDF

Instalacion:

```powershell
Install-Package QuestPDF
```

En un proyecto que califique para la licencia Community:

```csharp
QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
```

Ejemplo resumido:

```csharp
public async Task<IActionResult> ExportarPdf()
{
    var pacientes = await _context.Pacientes
        .AsNoTracking()
        .OrderBy(paciente => paciente.Apellido)
        .ToListAsync();

    byte[] pdf = Document.Create(documento =>
    {
        documento.Page(pagina =>
        {
            pagina.Margin(30);
            pagina.Header().Text("Listado de pacientes").FontSize(20).Bold();

            pagina.Content().Column(columna =>
            {
                foreach (var paciente in pacientes)
                {
                    columna.Item()
                        .Text($"{paciente.Nombre} {paciente.Apellido}");
                }
            });
        });
    }).GeneratePdf();

    return File(pdf, "application/pdf", "pacientes.pdf");
}
```

Antes de usar QuestPDF se deben revisar sus condiciones de licencia y escoger
la opcion que corresponda a la organizacion o al proyecto.

Documentacion:

- [Primeros pasos con QuestPDF](https://www.questpdf.com/quick-start.html)
- [Licencia de QuestPDF](https://www.questpdf.com/license/)
