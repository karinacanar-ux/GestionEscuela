using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using GestionEscuela.Areas.Identity.Data;


namespace GestionEscuela.Models;

public partial class EscuelaContext : IdentityDbContext<GestionEscuelaUser>

{
    public EscuelaContext(DbContextOptions<EscuelaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Clase> Clases { get; set; }

    public virtual DbSet<Estudiante> Estudiantes { get; set; }

    public virtual DbSet<EstudianteClase> EstudianteClases { get; set; }

    public virtual DbSet<Maestro> Maestros { get; set; }

    public virtual DbSet<MaestroClase> MaestroClases { get; set; }

    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<GestionEscuela.Models.Clase>(entity =>
        {
            entity.ToTable("Clase");

            entity.HasIndex(e => e.NombreClase, "UQ_Clase_Nombre").IsUnique();

            entity.HasIndex(e => new { e.Aula, e.Horario })
          .IsUnique()
          .HasDatabaseName("UQ_Clase_Aula_Horario");

            entity.Property(e => e.Aula).HasMaxLength(30);
            entity.Property(e => e.Horario).HasMaxLength(60);
            entity.Property(e => e.NombreClase).HasMaxLength(120);
        });

        modelBuilder.Entity<Estudiante>(entity =>
        {
            entity.ToTable("Estudiante");

            entity.Property(e => e.Apellido).HasMaxLength(80);
            entity.Property(e => e.Nombre).HasMaxLength(80);
            entity.Property(e => e.Grado).HasMaxLength(30);
           
        });

        modelBuilder.Entity<EstudianteClase>(entity =>
        {
            entity.ToTable("EstudianteClase");

            entity.HasIndex(e => new { e.EstudianteId, e.ClaseId }, "UQ_EstudianteClase").IsUnique();

            entity.Property(e => e.FechaMatricula).HasDefaultValueSql("(CONVERT([date],getdate()))");

            entity.HasOne(d => d.Clase).WithMany(p => p.EstudianteClases)
                .HasForeignKey(d => d.ClaseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EstudianteClase_Clase");

            entity.HasOne(d => d.Estudiante).WithMany(p => p.EstudianteClases)
                .HasForeignKey(d => d.EstudianteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EstudianteClase_Estudiante");
        });

        modelBuilder.Entity<Maestro>(entity =>
        {
            entity.ToTable("Maestro");

            entity.HasIndex(e => e.Email, "UQ_Maestro_Email").IsUnique();

            entity.Property(e => e.Apellido).HasMaxLength(80);
            entity.Property(e => e.Nombre).HasMaxLength(80);
            entity.Property(e => e.Especialidad).HasMaxLength(120);
            entity.Property(e => e.Email).HasMaxLength(120);
           ;
            
        });

        modelBuilder.Entity<MaestroClase>(entity =>
        {
            entity.ToTable("MaestroClase");

            entity.HasIndex(e => new { e.MaestroId, e.ClaseId }, "UQ_MaestroClase").IsUnique();

            
            entity.HasOne(d => d.Clase).WithMany(p => p.MaestroClases)
                .HasForeignKey(d => d.ClaseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MaestroClase_Clase");

            entity.HasOne(d => d.Maestro).WithMany(p => p.MaestroClases)
                .HasForeignKey(d => d.MaestroId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MaestroClase_Maestro");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
