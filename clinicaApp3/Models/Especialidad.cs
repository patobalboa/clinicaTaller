using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace clinicaApp3.Models;

/// <summary>
/// Representa una especialidad médica (ej: Cardiología, Pediatría).
/// Se relaciona con Cita: una especialidad puede tener MUCHAS citas.
/// </summary>
public partial class Especialidad
{
    public int Id { get; set; }

    // [Required] asegura que no se pueda guardar una especialidad sin descripción.
    [Required(ErrorMessage = "La descripción de la especialidad es obligatoria.")]
    [StringLength(255, MinimumLength = 3, ErrorMessage = "La descripción debe tener entre 3 y 255 caracteres.")]
    [Display(Name = "Descripción")]
    public string Descripcion { get; set; } = null!;

    // Una especialidad puede aparecer en MUCHAS citas.
    // Esta colección permite navegar desde una especialidad a todas sus citas.
    public virtual ICollection<Cita> Cita { get; set; } = new List<Cita>();
}
