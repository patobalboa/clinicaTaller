using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; // Necesario para usar validaciones como [Required], [StringLength], etc.

namespace clinicaApp3.Models;

/// <summary>
/// Representa a un paciente de la clínica.
/// El modelo es como el "molde" que define qué datos necesitamos guardar.
/// Analogía: es como una ficha de papel en la clínica, pero digital.
/// </summary>
public partial class Paciente
{
    // La clave primaria: identifica de forma única a cada paciente en la base de datos.
    // Analogía: es como el número de ficha del paciente.
    public int Id { get; set; }

    // [Required] significa que el campo es OBLIGATORIO: no puede estar vacío.
    // [StringLength] limita la cantidad de caracteres permitidos.
    // [Display] define el texto que se mostrará como etiqueta en el formulario.
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(255, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 255 caracteres.")]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = null!;

    [Required(ErrorMessage = "El apellido es obligatorio.")]
    [StringLength(255, MinimumLength = 2, ErrorMessage = "El apellido debe tener entre 2 y 255 caracteres.")]
    [Display(Name = "Apellido")]
    public string Apellido { get; set; } = null!;

    // El "?" significa que la fecha de nacimiento es OPCIONAL (puede ser null).
    // [DataType(DataType.Date)] le dice al navegador que muestre un selector de fecha.
    [DataType(DataType.Date)]
    [Display(Name = "Fecha de Nacimiento")]
    public DateOnly? FechaNacimiento { get; set; }

    // [Phone] valida que el valor tenga formato de número telefónico.
    [Phone(ErrorMessage = "El formato del teléfono no es válido.")]
    [StringLength(20, ErrorMessage = "El teléfono no puede tener más de 20 caracteres.")]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    // [EmailAddress] valida que el texto tenga formato de correo electrónico (que contenga @ y .)
    [EmailAddress(ErrorMessage = "El formato del correo electrónico no es válido.")]
    [StringLength(255, ErrorMessage = "El correo no puede tener más de 255 caracteres.")]
    [Display(Name = "Correo Electrónico")]
    public string? Email { get; set; }

    [StringLength(255, ErrorMessage = "La dirección no puede tener más de 255 caracteres.")]
    [Display(Name = "Dirección")]
    public string? Direccion { get; set; }

    // Foto guarda la RUTA de la imagen, no la imagen en sí.
    // ¿Por qué? Porque guardar imágenes en la BD la hace muy pesada y lenta.
    // En su lugar, guardamos una ruta como "/uploads/abc123.jpg" y la imagen va al servidor.
    [Display(Name = "Foto")]
    public string? Foto { get; set; }

    // ICollection<Cita> es una COLECCIÓN de citas asociadas a este paciente.
    // ¿Por qué ICollection? Porque un paciente puede tener MUCHAS citas (relación 1 a N).
    // Analogía: es como una carpeta con todos los registros del paciente.
    // Esta propiedad se llama "propiedad de navegación" en Entity Framework.
    public virtual ICollection<Cita> Cita { get; set; } = new List<Cita>();
}
