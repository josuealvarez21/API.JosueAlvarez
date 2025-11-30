using System.ComponentModel.DataAnnotations;
using System;

namespace perfil.front.Models
{
    public class ComentariosDto
    {
        public int Id { get; set; } = 0;

        [Required(ErrorMessage = "El contenido del comentario es obligatorio.")]
        // CRÍTICO: Renombrado para coincidir con el Back-End
        public string Comentario { get; set; } = string.Empty;

        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "El perfil asociado es obligatorio.")]
        public int JosueAlvarezId { get; set; }
    }
}