using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GestionEscuela.Models
{
    public partial class Maestro
    {
        public int MaestroId { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(80)]
        public string Nombre { get; set; } = null!;

        [Required(ErrorMessage = "El apellido es obligatorio.")]
        [StringLength(80)]
        public string Apellido { get; set; } = null!;

        [Required(ErrorMessage = "La especialidad es obligatoria.")]
        [StringLength(120)]
        public string Especialidad { get; set; } = null!;

        [Required(ErrorMessage = "El email es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingrese un email válido.")]
        [StringLength(120)]
        public string Email { get; set; } = null!;
    
        public virtual ICollection<MaestroClase> MaestroClases { get; set; } = new List<MaestroClase>();
    }
}
