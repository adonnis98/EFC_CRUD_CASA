using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace EFC_CRUD.Contexto
{
    public class ProyectContext : DbContext
    {
        public DbSet<Models.Libros> Libros => Set<Models.Libros>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-ILL864I;Database=BIBLIOTECA;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Models.Libros>().ToTable("LIBROS");
            modelBuilder.Entity<Models.Libros>().HasKey(l => l.id);
            modelBuilder.Entity<Models.Libros>().Property(l => l.id).HasColumnName("Id_LIBRO").ValueGeneratedOnAdd();
            modelBuilder.Entity<Models.Libros>().Property(l => l.nombre).HasColumnName("NOMBRE").IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Models.Libros>().Property(l => l.autor).HasColumnName("AUTOR").IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Models.Libros>().Property(l => l.fechaPublicacion).HasColumnName("FECHA_PUBLICACION").IsRequired();
            modelBuilder.Entity<Models.Libros>().Property(l => l.genero).HasColumnName("GENERO").IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Models.Libros>().Property(l => l.editorial).HasColumnName("EDITORIAL").IsRequired().HasMaxLength(100);
        }
    }
}
