using System;
using System.Collections.Generic;

namespace GestionEscuela.Models;

public partial class EstudianteClase
{
    public int EstudianteClaseId { get; set; }

    public int EstudianteId { get; set; }

    public int ClaseId { get; set; }

    public DateOnly FechaMatricula { get; set; }

    public virtual Clase Clase { get; set; } = null!;

    public virtual Estudiante Estudiante { get; set; } = null!;
}
