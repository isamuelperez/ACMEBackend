using ACME.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACME.Infrasctructure.Data
{
    public class ACMEDbContext : DbContext
    {
        public ACMEDbContext(DbContextOptions<ACMEDbContext> options) : base(options) { }

        public DbSet<Persona> Personas { get; set; }
        public DbSet<PersonaNatural> PersonasNaturales { get; set; }
        public DbSet<PersonaJuridica> PersonasJuridicas { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<PersonaRol> PersonasRoles { get; set; }
        public DbSet<CuentaAhorro> CuentasAhorro { get; set; }
        public DbSet<CuentaAhorroTitular> CuentasAhorroTitulares { get; set; }
        public DbSet<MovimientoCuentaAhorro> MovimientosCuentaAhorro { get; set; }
        public DbSet<TarjetaCredito> TarjetasCredito { get; set; }
        public DbSet<MovimientoTarjetaCredito> MovimientosTarjetaCredito { get; set; }
        public DbSet<Accionista> Accionistas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Persona>().ToTable("Personas");

            modelBuilder.Entity<PersonaNatural>().ToTable("PersonasNaturales");
            modelBuilder.Entity<PersonaNatural>()
                .HasIndex(p => p.NumeroDocumento)
                .IsUnique();
            modelBuilder.Entity<PersonaJuridica>()
                .ToTable("PersonasJuridicas");
            modelBuilder.Entity<PersonaJuridica>()
                .HasOne(pj => pj.RepresentanteLegal)
                .WithMany()
                .HasForeignKey(pj => pj.RepresentanteLegalID)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<PersonaJuridica>()
                .HasIndex(p => p.NIT).IsUnique();

            modelBuilder.Entity<PersonaRol>()
                .HasKey(pr => new { pr.PersonaID, pr.RolID });

            modelBuilder.Entity<CuentaAhorroTitular>()
                .HasKey(cat => new { cat.CuentaAhorroID, cat.PersonaID });

            modelBuilder.Entity<Accionista>()
                .HasKey(a => new { a.PersonaJuridicaID, a.AccionistaID });
            modelBuilder.Entity<Accionista>()
                .HasOne(a => a.PersonaJuridica)
                .WithMany(pj => pj.Accionistas)
                .HasForeignKey(a => a.PersonaJuridicaID)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Accionista>()
                .HasOne(a => a.Accionist)
                .WithMany()
                .HasForeignKey(a => a.AccionistaID)
                .OnDelete(DeleteBehavior.NoAction); 

            modelBuilder.Entity<Persona>().Ignore(p => p.Roles);
        }

    }
}
