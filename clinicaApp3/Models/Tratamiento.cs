using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace clinicaApp3.Models;

/// <summary>
/// Representa un tratamiento médico asociado a una cita.
/// Registra lo que el médico indicó durante la consulta.
/// </summary>
public partial class Tratamiento
{
    public int Id { get; set; }

    // CitaId es la clave foránea que relaciona este tratamiento con una cita específica.
    // ¿Por qué usar Id en lugar de el objeto completo?
    // Porque en la base de datos solo guardamos el número (más eficiente).
    [Display(Name = "Cita")]
    public int? CitaId { get; set; }

    // Las notas del tratamiento: diagnóstico, medicamentos, indicaciones.
    // [DataType(DataType.MultilineText)] muestra un textarea en el formulario.
    [DataType(DataType.MultilineText)]
    [Display(Name = "Notas del Tratamiento")]
    public string? Notas { get; set; }

    // La fecha se registra automáticamente cuando se crea el tratamiento.
    // [DataType(DataType.DateTime)] mejora la visualización en formularios.
    [DataType(DataType.DateTime)]
    [Display(Name = "Fecha de Registro")]
    public DateTime? FechaRegistro { get; set; }

    // Propiedad de navegación: permite acceder a la cita completa desde el tratamiento.
    // Ejemplo de uso: tratamiento.Cita.FechaHora
    public virtual Cita? Cita { get; set; }
}
