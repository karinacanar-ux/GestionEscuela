using System;
using System.Collections.Generic;

namespace GestionEscuela.Models
{
    public class MaestroClase
    {
        public int MaestroClaseId { get; set; }

        public int MaestroId { get; set; }
        public int ClaseId { get; set; }

        public Maestro? Maestro { get; set; }
        public Clase? Clase { get; set; }
    }
}
