using Microsoft.EntityFrameworkCore;

namespace CursosApi.Models;

public class CursosContext : DbContext
{
    public CursosContext(DbContextOptions<CursosContext> options) : base(options)
    {
    }

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Instructor> Instructores => Set<Instructor>();
    public DbSet<Curso> Cursos => Set<Curso>();
    public DbSet<Alumno> Alumnos => Set<Alumno>();
    public DbSet<Inscripcion> Inscripciones => Set<Inscripcion>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>().HasIndex(c => c.Nombre).IsUnique();
        modelBuilder.Entity<Instructor>().HasIndex(i => i.Email).IsUnique();
        modelBuilder.Entity<Alumno>().HasIndex(a => a.Email).IsUnique();
        modelBuilder.Entity<Usuario>().HasIndex(u => u.NombreUsuario).IsUnique();
        modelBuilder.Entity<Inscripcion>().HasIndex(i => new { i.AlumnoId, i.CursoId }).IsUnique();

        modelBuilder.Entity<Curso>()
            .HasOne(c => c.Categoria)
            .WithMany(c => c.Cursos)
            .HasForeignKey(c => c.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Curso>()
            .HasOne(c => c.Instructor)
            .WithMany(i => i.Cursos)
            .HasForeignKey(c => c.InstructorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Inscripcion>()
            .HasOne(i => i.Alumno)
            .WithMany(a => a.Inscripciones)
            .HasForeignKey(i => i.AlumnoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Inscripcion>()
            .HasOne(i => i.Curso)
            .WithMany(c => c.Inscripciones)
            .HasForeignKey(i => i.CursoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
