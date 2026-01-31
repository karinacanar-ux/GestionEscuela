using System;
using System.Collections.Generic;

namespace GestionEscuela.Models;

public partial class Estudiante
{
    public int EstudianteId { get; set; }

    public string Nombre { get; set; } = null!;

    public string Apellido { get; set; } = null!;

    public DateOnly FechaNacimiento { get; set; }

    public string Grado { get; set; } = null!;

    public virtual ICollection<EstudianteClase> EstudianteClases { get; set; } = new List<EstudianteClase>();
}
