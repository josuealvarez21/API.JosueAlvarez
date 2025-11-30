using Microsoft.EntityFrameworkCore;
using perfil.back.Models;

namespace perfil.back.Data
{
    public class PerfilDbContext : DbContext
    {
        public PerfilDbContext(DbContextOptions<PerfilDbContext> options) : base(options)
        {
        }

        public DbSet<JosueAlvarez> Perfiles { get; set; }
        public DbSet<Comentarios> Comentarios { get; set; }
    }
}