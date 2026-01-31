using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GestionEscuela.ViewModels
{
    public class MaestroClaseCreateVM
    {
        [Required]
        public int MaestroId { get; set; }

        [Required]
        public int ClaseId { get; set; }

        public List<SelectListItem> Maestros { get; set; } = new();
        public List<SelectListItem> Clases { get; set; } = new();

        // Para mostrar tablita en la misma vista (opcional pero recomendado)
        public List<AsignacionFilaVM> AsignacionesActuales { get; set; } = new();
    }

    public class AsignacionFilaVM
    {
        public int MaestroClaseId { get; set; }
        public string Maestro { get; set; } = "";
        public string Especialidad { get; set; } = "";
        public string Clase { get; set; } = "";
        public string Aula { get; set; } = "";
        public string Horario { get; set; } = "";
    }
}
