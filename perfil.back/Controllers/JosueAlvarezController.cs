using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using perfil.back.Data;
using perfil.back.Models;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using System.Linq;
using System;
using System.Threading.Tasks;

namespace perfil.back.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JosueAlvarezController : ControllerBase
    {
        private readonly PerfilDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public JosueAlvarezController(PerfilDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // -------------------------------------------------------------------
        // 1. GET: Obtener Todos
        // -------------------------------------------------------------------
        [HttpGet]
        public async Task<ActionResult<IEnumerable<JosueAlvarez>>> GetPerfiles()
        {
            return await _context.Perfiles.Include(p => p.Comentarios).ToListAsync();
        }

        // -------------------------------------------------------------------
        // 2. GET: Obtener por ID
        // -------------------------------------------------------------------
        [HttpGet("{id}")]
        public async Task<ActionResult<JosueAlvarez>> GetPerfil(int id)
        {
            var perfil = await _context.Perfiles
                .Include(p => p.Comentarios)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (perfil == null)
            {
                return NotFound();
            }

            return perfil;
        }

        // -------------------------------------------------------------------
        // 3. POST: Crear Nuevo Perfil (URL y Archivo Opcionales)
        // -------------------------------------------------------------------
        [HttpPost]
        [DisableRequestSizeLimit]
        [RequestSizeLimit(2147483647)]
        public async Task<ActionResult<JosueAlvarez>> PostJosueAlvarez(
            [FromForm] string Nombre,
            [FromForm] string Tel,
            [FromForm] string Direccion,
            [FromForm] string? FotoUrl, // ⬅️ Acepta nulo o vacío
            IFormFile? imageFile)
        {
            var profile = new JosueAlvarez
            {
                Nombre = Nombre,
                Tel = Tel,
                Direccion = Direccion,
                FotoUrl = FotoUrl ?? string.Empty // Asigna string.Empty si FotoUrl es null
            };

            if (imageFile != null)
            {
                // Si se sube un archivo, la URL local sobrescribe cualquier valor previo.
                var uniqueFileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
                var filePath = Path.Combine(_environment.ContentRootPath, "Images", uniqueFileName);

                try
                {
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }
                    profile.FotoUrl = $"{Request.Scheme}://{Request.Host}/Images/{uniqueFileName}";
                }
                catch (Exception ex)
                {
                    return StatusCode(500, $"Error al guardar el archivo: {ex.Message}");
                }
            }

            _context.Perfiles.Add(profile);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPerfiles), new { id = profile.Id }, profile);
        }

        // -------------------------------------------------------------------
        // 4. PUT: Actualizar Perfil (URL y Archivo Opcionales)
        // -------------------------------------------------------------------
        [HttpPut("{id}")]
        [DisableRequestSizeLimit]
        [RequestSizeLimit(2147483647)]
        public async Task<IActionResult> PutJosueAlvarez(int id,
            [FromForm] string Nombre,
            [FromForm] string Tel,
            [FromForm] string Direccion,
            [FromForm] string? FotoUrl, // ⬅️ Acepta nulo o vacío
            IFormFile? imageFile)
        {
            var existingProfile = await _context.Perfiles.FindAsync(id);
            if (existingProfile == null)
            {
                return NotFound();
            }

            existingProfile.Nombre = Nombre;
            existingProfile.Tel = Tel;
            existingProfile.Direccion = Direccion;

            // 3. Lógica de Subida/Reemplazo de Archivo
            if (imageFile != null)
            {
                // Si se sube un nuevo archivo, elimina el anterior.
                EliminarArchivoLocal(existingProfile.FotoUrl);

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
                var filePath = Path.Combine(_environment.ContentRootPath, "Images", uniqueFileName);

                try
                {
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }
                    existingProfile.FotoUrl = $"{Request.Scheme}://{Request.Host}/Images/{uniqueFileName}";
                }
                catch (Exception ex)
                {
                    return StatusCode(500, $"Error al guardar el nuevo archivo: {ex.Message}");
                }
            }
            // 4. Lógica de Actualización de URL o Eliminación Total de Imagen
            else
            {
                // Si la nueva FotoUrl es diferente a la existente (ej. se borró o se puso una URL externa)
                if (existingProfile.FotoUrl != FotoUrl)
                {
                    // Eliminar solo si la anterior era un archivo local
                    EliminarArchivoLocal(existingProfile.FotoUrl);
                }
                // Asignar el nuevo valor (puede ser null o string.Empty)
                existingProfile.FotoUrl = FotoUrl ?? string.Empty;
            }

            // 5. Guardar cambios en la base de datos
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Perfiles.Any(e => e.Id == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            // Devolver 200 OK con el objeto JSON
            return Ok(existingProfile);
        }

        // -------------------------------------------------------------------
        // 5. DELETE: Eliminar Perfil
        // -------------------------------------------------------------------
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteJosueAlvarez(int id)
        {
            var profile = await _context.Perfiles.FindAsync(id);
            if (profile == null)
            {
                return NotFound();
            }

            EliminarArchivoLocal(profile.FotoUrl);

            _context.Perfiles.Remove(profile);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // -------------------------------------------------------------------
        // MÉTODO AUXILIAR: Lógica de Eliminación de Archivo
        // -------------------------------------------------------------------
        private void EliminarArchivoLocal(string? fotoUrl)
        {
            // Solo elimina si la URL no está vacía y no empieza con "http" (es decir, es una ruta local)
            if (!string.IsNullOrEmpty(fotoUrl) && !fotoUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                string fileName = Path.GetFileName(new Uri(fotoUrl).LocalPath);
                var filePath = Path.Combine(_environment.ContentRootPath, "Images", fileName);

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
        }
    }
}