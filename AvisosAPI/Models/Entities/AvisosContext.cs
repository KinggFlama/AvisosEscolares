using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AvisosAPI.Models.Entities;

public partial class AvisosContext : DbContext
{
    public AvisosContext()
    {
    }

    public AvisosContext(DbContextOptions<AvisosContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Escuelas> Escuelas { get; set; }

    public virtual DbSet<Grupos> Grupos { get; set; }

    public virtual DbSet<Alumnos> Alumnos { get; set; }

    public virtual DbSet<Maestros> Maestros { get; set; }

    public virtual DbSet<AvisosGenerales> AvisosGenerales { get; set; }

    public virtual DbSet<AvisosPersonales> AvisosPersonales { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Escuelas>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("escuelas");

            entity.HasIndex(e => e.Clave, "UQ_Escuelas_Clave").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Clave).HasMaxLength(20);
        });

        modelBuilder.Entity<Grupos>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("grupos");

            entity.HasIndex(e => e.IdEscuela, "FK_Grupos_Escuelas_IdEscuela");

            entity.Property(e => e.Nombre).HasMaxLength(50);

            entity.HasOne(d => d.IdEscuelaNavigation).WithMany(p => p.Grupos)
                .HasForeignKey(d => d.IdEscuela)
                .HasConstraintName("FK_Grupos_Escuelas_IdEscuela");
        });

        modelBuilder.Entity<Alumnos>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("alumnos");

            entity.HasIndex(e => e.Clave, "UQ_Alumnos_Clave").IsUnique();
            entity.HasIndex(e => e.IdEscuela, "FK_Alumnos_Escuelas_IdEscuela");
            entity.HasIndex(e => e.IdGrupo, "FK_Alumnos_Grupos_IdGrupo");

            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Clave).HasMaxLength(20);
            entity.Property(e => e.Contraseña).HasMaxLength(64);

            entity.HasOne(d => d.IdEscuelaNavigation).WithMany(p => p.Alumnos)
                .HasForeignKey(d => d.IdEscuela)
                .HasConstraintName("FK_Alumnos_Escuelas_IdEscuela");

            entity.HasOne(d => d.IdGrupoNavigation).WithMany(p => p.Alumnos)
                .HasForeignKey(d => d.IdGrupo)
                .HasConstraintName("FK_Alumnos_Grupos_IdGrupo");
        });

        modelBuilder.Entity<Maestros>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("maestros");

            entity.HasIndex(e => e.Clave, "UQ_Maestros_Clave").IsUnique();
            entity.HasIndex(e => e.IdEscuela, "FK_Maestros_Escuelas_IdEscuela");
            entity.HasIndex(e => e.IdGrupo, "FK_Maestros_Grupos_IdGrupo");

            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Clave).HasMaxLength(20);
            entity.Property(e => e.Contraseña).HasMaxLength(64);

            entity.HasOne(d => d.IdEscuelaNavigation).WithMany(p => p.Maestros)
                .HasForeignKey(d => d.IdEscuela)
                .HasConstraintName("FK_Maestros_Escuelas_IdEscuela");

            entity.HasOne(d => d.IdGrupoNavigation).WithMany(p => p.Maestros)
                .HasForeignKey(d => d.IdGrupo)
                .HasConstraintName("FK_Maestros_Grupos_IdGrupo");
        });

        modelBuilder.Entity<AvisosGenerales>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("avisosgenerales");

            entity.HasIndex(e => e.IdEscuela, "FK_AvisosGenerales_Escuelas_IdEscuela");

            entity.Property(e => e.Titulo).HasMaxLength(100);
            entity.Property(e => e.Contenido).HasMaxLength(1000);
            entity.Property(e => e.FechaPublicacion)
                .HasColumnType("datetime")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.FechaCaducidad).HasColumnType("datetime");

            entity.HasOne(d => d.IdEscuelaNavigation).WithMany(p => p.AvisosGenerales)
                .HasForeignKey(d => d.IdEscuela)
                .HasConstraintName("FK_AvisosGenerales_Escuelas_IdEscuela");
        });

        modelBuilder.Entity<AvisosPersonales>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("avisospersonales");

            entity.HasIndex(e => e.IdMaestro, "FK_AvisosPersonales_Maestros_IdMaestro");
            entity.HasIndex(e => e.IdAlumno, "FK_AvisosPersonales_Alumnos_IdAlumno");

            entity.Property(e => e.Titulo).HasMaxLength(100);
            entity.Property(e => e.Contenido).HasMaxLength(1000);
            entity.Property(e => e.FechaEnvio)
                .HasColumnType("datetime")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.FechaCaducidad).HasColumnType("datetime");
            entity.Property(e => e.FechaLectura).HasColumnType("datetime");

            entity.HasOne(d => d.IdMaestroNavigation).WithMany(p => p.AvisosPersonales)
                .HasForeignKey(d => d.IdMaestro)
                .HasConstraintName("FK_AvisosPersonales_Maestros_IdMaestro");

            entity.HasOne(d => d.IdAlumnoNavigation).WithMany(p => p.AvisosPersonales)
                .HasForeignKey(d => d.IdAlumno)
                .HasConstraintName("FK_AvisosPersonales_Alumnos_IdAlumno");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
