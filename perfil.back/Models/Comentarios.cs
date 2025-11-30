using System.ComponentModel.DataAnnotations;
using System;
using System.Text.Json.Serialization; // Directiva CRÍTICA

namespace perfil.back.Models
{
    public class Comentarios
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El campo Comentario es obligatorio.")]
        // CRÍTICO: El nombre correcto que tu API espera.
        public string Comentario { get; set; } = string.Empty;

        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required]
        public int JosueAlvarezId { get; set; }

        // CRÍTICO: Ignora esta propiedad al recibir JSON del Front-End, 
        // eliminando el error de conversión de JosueAlvarez.
        [JsonIgnore]
        public JosueAlvarez? Perfil { get; set; }
    }
}