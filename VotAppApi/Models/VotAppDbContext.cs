using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace VotAppApi.Models;

public partial class VotAppDbContext : DbContext
{
    public VotAppDbContext()
    {
    }

    public VotAppDbContext(DbContextOptions<VotAppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Administrador> Administrador { get; set; }

    public virtual DbSet<Candidato> Candidato { get; set; }

    public virtual DbSet<ListaNominal> ListaNominal { get; set; }

    public virtual DbSet<Votante> Votante { get; set; }

    public virtual DbSet<Voto> Voto { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("name=SqlServerConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Administrador>(entity =>
        {
            entity.HasKey(e => e.IdAdministrador);

            entity.HasIndex(e => e.Correo, "UQ_Administrador_Correo").IsUnique();

            entity.Property(e => e.Apellidos)
                .HasMaxLength(80)
                .IsUnicode(false);
            entity.Property(e => e.Contraseña)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Correo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FkidListaNominal).HasColumnName("FKIdListaNominal");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.FkidListaNominalNavigation).WithMany(p => p.Administrador)
                .HasForeignKey(d => d.FkidListaNominal)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Administrador_ListaNominal");
        });

        modelBuilder.Entity<Candidato>(entity =>
        {
            entity.HasKey(e => e.IdCandidato);

            entity.Property(e => e.NombreCandidato)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PartidoCoalicion)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ListaNominal>(entity =>
        {
            entity.HasKey(e => e.IdListaNominal);

            entity.HasIndex(e => e.NombreEstado, "UQ_ListaNominal_Nombre").IsUnique();

            entity.Property(e => e.Activa).HasDefaultValue(true);
            entity.Property(e => e.NombreEstado)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Votante>(entity =>
        {
            entity.HasKey(e => e.ClaveElector);

            entity.HasIndex(e => e.Correo, "UQ_Votante_Correo").IsUnique();

            entity.HasIndex(e => e.Telefono, "UQ_Votante_Telefono").IsUnique();

            entity.Property(e => e.ClaveElector)
                .HasMaxLength(18)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Apellidos)
                .HasMaxLength(80)
                .IsUnicode(false);
            entity.Property(e => e.Contraseña)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Correo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EstadoCredencial).HasDefaultValue(true);
            entity.Property(e => e.FkidListaNominal).HasColumnName("FKIdListaNominal");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Telefono)
                .HasMaxLength(15)
                .IsUnicode(false);

            entity.HasOne(d => d.FkidListaNominalNavigation).WithMany(p => p.Votante)
                .HasForeignKey(d => d.FkidListaNominal)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Votante_ListaNominal");
        });

        modelBuilder.Entity<Voto>(entity =>
        {
            entity.HasKey(e => e.IdVoto);

            entity.Property(e => e.FechaHoraEmision).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.FkidCandidato).HasColumnName("FKIdCandidato");
            entity.Property(e => e.FkidListaNominal).HasColumnName("FKIdListaNominal");

            entity.HasOne(d => d.FkidCandidatoNavigation).WithMany(p => p.Voto)
                .HasForeignKey(d => d.FkidCandidato)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Voto_Candidato");

            entity.HasOne(d => d.FkidListaNominalNavigation).WithMany(p => p.Voto)
                .HasForeignKey(d => d.FkidListaNominal)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Voto_ListaNominal");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
