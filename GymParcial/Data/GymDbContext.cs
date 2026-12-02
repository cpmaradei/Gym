using System;
using System.Configuration;
using GymParcial.Models;
using Microsoft.EntityFrameworkCore;

namespace GymParcial.Data
{
    public class GymDbContext : DbContext
    {
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Membresia> Membresias { get; set; }
        public DbSet<Inscripcion> Inscripciones { get; set; }
        public DbSet<Entrenador> Entrenadores { get; set; }
        public DbSet<Rutina> Rutinas { get; set; }
        public DbSet<ClienteRutina> ClienteRutinas { get; set; }
        public DbSet<Asistencia> Asistencias { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<Equipo> Equipos { get; set; }
        public DbSet<UsoEquipo> UsosEquipo { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var connectionString = ConfigurationManager.ConnectionStrings["GymDbContext"].ConnectionString;
                connectionString = connectionString.Replace("|DataDirectory|", AppDomain.CurrentDomain.GetData("DataDirectory") as string);
                optionsBuilder.UseSqlServer(connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Cliente>()
                .HasIndex(c => c.Documento)
                .IsUnique();

            modelBuilder.Entity<Inscripcion>()
                .HasOne(i => i.Cliente)
                .WithMany(c => c.Inscripciones)
                .HasForeignKey(i => i.ClienteId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Inscripcion>()
                .HasOne(i => i.Membresia)
                .WithMany(m => m.Inscripciones)
                .HasForeignKey(i => i.MembresiaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Rutina>()
                .HasOne(r => r.Entrenador)
                .WithMany(e => e.Rutinas)
                .HasForeignKey(r => r.EntrenadorId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<ClienteRutina>()
                .HasOne(cr => cr.Cliente)
                .WithMany(c => c.ClienteRutinas)
                .HasForeignKey(cr => cr.ClienteId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ClienteRutina>()
                .HasOne(cr => cr.Rutina)
                .WithMany(r => r.ClienteRutinas)
                .HasForeignKey(cr => cr.RutinaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Asistencia>()
                .HasOne(a => a.Cliente)
                .WithMany(c => c.Asistencias)
                .HasForeignKey(a => a.ClienteId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Pago>()
                .HasOne(p => p.Cliente)
                .WithMany(c => c.Pagos)
                .HasForeignKey(p => p.ClienteId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Pago>()
                .HasOne(p => p.Inscripcion)
                .WithMany(i => i.Pagos)
                .HasForeignKey(p => p.InscripcionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UsoEquipo>()
                .HasOne(u => u.Equipo)
                .WithMany(e => e.Usos)
                .HasForeignKey(u => u.EquipoId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UsoEquipo>()
                .HasOne(u => u.Cliente)
                .WithMany(c => c.UsosEquipo)
                .HasForeignKey(u => u.ClienteId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
