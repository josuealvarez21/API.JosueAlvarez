using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using perfil.back.Data;
using perfil.back.Models;
using System.Linq;
using System;

namespace perfil.back.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComentariosController : ControllerBase
    {
        private readonly PerfilDbContext _context;

        public ComentariosController(PerfilDbContext context)
        {
            _context = context;
        }

        // -------------------------------------------------------------------
        // 1. GET: Obtener Comentarios por Perfil ID
        // -------------------------------------------------------------------
        [HttpGet("ByProfile/{perfilId}")]
        public async Task<ActionResult<IEnumerable<Comentarios>>> GetComentariosByProfile(int perfilId)
        {
            // Usando JosueAlvarezId (asumiendo que es la FK al perfil)
            return await _context.Comentarios
                .Where(c => c.JosueAlvarezId == perfilId)
                .OrderByDescending(c => c.Fecha)
                .ToListAsync();
        }

        // -------------------------------------------------------------------
        // 2. POST: Crear Nuevo Comentario
        // -------------------------------------------------------------------
        [HttpPost]
        public async Task<ActionResult<Comentarios>> PostComentarios(Comentarios comentario)
        {
            // Verificación estándar de modelo
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Anular la propiedad de navegación para evitar errores de referencia circular en JSON.
            comentario.Perfil = null;

            // Asegurarse de que la fecha se establezca
            comentario.Fecha = DateTime.Now;

            _context.Comentarios.Add(comentario);
            await _context.SaveChangesAsync();

            // Devuelve 201 Created con el objeto
            return CreatedAtAction(nameof(GetComentariosByProfile), new { perfilId = comentario.JosueAlvarezId }, comentario);
        }

        // -------------------------------------------------------------------
        // 3. PUT: Actualizar Comentario
        // -------------------------------------------------------------------
        [HttpPut("{id}")]
        public async Task<IActionResult> PutComentarios(int id, Comentarios comentario)
        {
            if (id != comentario.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del comentario.");
            }

            // Verificación estándar de modelo
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingComment = await _context.Comentarios.FindAsync(id);
            if (existingComment == null) return NotFound();

            // Actualizar solo las propiedades que pueden cambiar
            existingComment.Comentario = comentario.Comentario;

            // La fecha no se actualiza intencionalmente
            // _context.Entry(existingComment).State = EntityState.Modified; // FindAsync ya marca la entidad como Modified

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Comentarios.Any(e => e.Id == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            // 🔥 SOLUCIÓN CRÍTICA: Devuelve 200 OK con el objeto JSON para evitar JsonException en Blazor.
            return Ok(existingComment);
        }

        // -------------------------------------------------------------------
        // 4. DELETE: Eliminar Comentario
        // -------------------------------------------------------------------
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComentarios(int id)
        {
            var comentario = await _context.Comentarios.FindAsync(id);
            if (comentario == null)
            {
                return NotFound();
            }

            _context.Comentarios.Remove(comentario);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}