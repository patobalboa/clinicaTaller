using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace clinicaApp3.Models;

/// <summary>
/// Representa a un médico de la clínica.
/// Tiene una relación con Cita: un médico puede atender MUCHAS citas.
/// </summary>
public partial class Medico
{
    // Clave primaria autogenerada por la base de datos.
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del médico es obligatorio.")]
    [StringLength(255, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 255 caracteres.")]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = null!;

    [Required(ErrorMessage = "El apellido del médico es obligatorio.")]
    [StringLength(255, MinimumLength = 2, ErrorMessage = "El apellido debe tener entre 2 y 255 caracteres.")]
    [Display(Name = "Apellido")]
    public string Apellido { get; set; } = null!;

    // La especialidad del médico: Cardiología, Pediatría, etc.
    [Required(ErrorMessage = "La especialidad es obligatoria.")]
    [StringLength(255, ErrorMessage = "La especialidad no puede tener más de 255 caracteres.")]
    [Display(Name = "Especialidad")]
    public string Especialidad { get; set; } = null!;

    [Phone(ErrorMessage = "El formato del teléfono no es válido.")]
    [StringLength(20, ErrorMessage = "El teléfono no puede tener más de 20 caracteres.")]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [EmailAddress(ErrorMessage = "El formato del correo electrónico no es válido.")]
    [StringLength(255, ErrorMessage = "El correo no puede tener más de 255 caracteres.")]
    [Display(Name = "Correo Electrónico")]
    public string? Email { get; set; }

    // Propiedad de navegación: lista de todas las citas que atiende este médico.
    // "virtual" permite a EF cargar los datos relacionados de forma diferida (Lazy Loading).
    public virtual ICollection<Cita> Cita { get; set; } = new List<Cita>();
}
