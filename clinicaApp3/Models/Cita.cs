using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace clinicaApp3.Models;

/// <summary>
/// Representa una cita médica.
/// Es el "nodo central" del sistema: une a un Paciente, un Médico y una Especialidad.
/// Analogía: es como el turno en la agenda del médico.
/// </summary>
public partial class Cita
{
    public int Id { get; set; }

    // PacienteId es una CLAVE FORÁNEA (Foreign Key).
    // ¿Qué es una clave foránea? Es un número que "apunta" a un registro en otra tabla.
    // Aquí PacienteId guarda el Id del paciente de la tabla "pacientes".
    // Analogía: es como escribir el número de ficha del paciente en la agenda.
    [Display(Name = "Paciente")]
    public int? PacienteId { get; set; }

    // Igual que PacienteId pero para el médico.
    [Display(Name = "Médico")]
    public int? MedicoId { get; set; }

    // Igual que PacienteId pero para la especialidad.
    [Display(Name = "Especialidad")]
    public int? EspecialidadId { get; set; }

    // [Required] y [DataType] juntos: campo obligatorio con formato de fecha y hora.
    [Required(ErrorMessage = "La fecha y hora de la cita es obligatoria.")]
    [DataType(DataType.DateTime)]
    [Display(Name = "Fecha y Hora")]
    public DateTime FechaHora { get; set; }

    // Estado puede ser: programada, completada, cancelada.
    [Required(ErrorMessage = "El estado de la cita es obligatorio.")]
    [StringLength(20, ErrorMessage = "El estado no puede tener más de 20 caracteres.")]
    [Display(Name = "Estado")]
    public string Estado { get; set; } = null!;

    // Propiedades de NAVEGACIÓN: permiten acceder a los objetos relacionados.
    // Por ejemplo: cita.Paciente.Nombre en lugar de buscar el paciente manualmente.
    // EF Core las carga automáticamente cuando usamos .Include() en las consultas.
    public virtual Especialidad? Especialidad { get; set; }
    public virtual Medico? Medico { get; set; }
    public virtual Paciente? Paciente { get; set; }

    // Una cita puede tener MUCHOS tratamientos registrados.
    public virtual ICollection<Tratamiento> Tratamientos { get; set; } = new List<Tratamiento>();
}
