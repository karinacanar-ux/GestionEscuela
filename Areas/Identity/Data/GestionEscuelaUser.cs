using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace GestionEscuela.Areas.Identity.Data;

// Add profile data for application users by adding properties to the GestionEscuelaUser class
public class GestionEscuelaUser : IdentityUser
{
    [Required]
    [StringLength(80)]
    public string Nombre { get; set; }

    [Required]
    [StringLength(80)]
    public string Apellido { get; set; }
}

