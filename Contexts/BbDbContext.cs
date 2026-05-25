using bibliotec.Models;
using Microsoft.EntityFrameworkCore;

namespace bibliotec.Contexts
{
    public class BbDbContext : DbContext
    {
        public BbDbContext (DbContextOptions<BbDbContext> options) : base(options){}

        public DbSet<Usuario> Categoria {get; set;} = null!;
        public DbSet<Usuario> Livro {get; set;} = null!;
        public DbSet<Usuario> LivroCategoria {get; set;} = null!;
        public DbSet<Usuario> Reserva {get; set;} = null!;
        public DbSet<Usuario> Usuario {get; set;} = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LivroCategoria>().HasKey(lc => new {lc.LivroId, lc.CategoriaId});
        }
    }
}