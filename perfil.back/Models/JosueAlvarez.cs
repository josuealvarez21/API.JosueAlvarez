using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace perfil.back.Models
{
    public class JosueAlvarez
    {
        [Key]
        public int Id { get; set; }

        // Mantenemos [Required] en Nombre, que es la validación estándar.
        [Required]
        public string Nombre { get; set; }

        public string Tel { get; set; }
        public string Direccion { get; set; }
        public string FotoUrl { get; set; }

        // Propiedad de navegación
        public ICollection<Comentarios> Comentarios { get; set; } = new List<Comentarios>();
    }
}