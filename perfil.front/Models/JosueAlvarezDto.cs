using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace perfil.front.Models
{
    public class JosueAlvarezDto
    {
        // En Blazor, lo inicializamos a 0 para indicar un nuevo registro.
        public int Id { get; set; } = 0;

        // CRÍTICO: Debe tener [Required] si tu modelo del back-end lo tiene.
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Nombre { get; set; } = string.Empty;

        public string? Tel { get; set; }
        public string? Direccion { get; set; }
        public string? FotoUrl { get; set; }

        // La lista de comentarios debe ser inicializada para evitar NullReferenceException
        public ICollection<ComentariosDto> Comentarios { get; set; } = new List<ComentariosDto>();
    }
}