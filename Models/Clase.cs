using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GestionEscuela.Models;

public partial class Clase
{
    public int ClaseId { get; set; }

    [Required (ErrorMessage ="El nombre de la clase es obligatorio")]    
    public string NombreClase { get; set; } = null!;

    [Required (ErrorMessage ="El aula es obligatoria")]  
    public string? Aula { get; set; }

    [Required (ErrorMessage ="Seleccione un horario")]
    public string Horario { get; set; } = null!;


    public virtual ICollection<EstudianteClase> EstudianteClases { get; set; } = new List<EstudianteClase>();

    public virtual ICollection<MaestroClase> MaestroClases { get; set; } = new List<MaestroClase>();
}
