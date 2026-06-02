using GestionIncidents.Enums;
using GestionIncidents.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GestionIncidents.Data
{
    public class ApplicationDbContext : IdentityDbContext<BaseUser, IdentityRole<int>, int>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Incident> Incidents { get; set; }
        public DbSet<Notification> Notifications { get; set; }

       public DbSet<Technicien> Techniciens { get; set; }
          public DbSet<Utilisateur> Utilisateurs { get; set; }
          public DbSet<Responsable> Responsables { get; set; }

        public DbSet<AppSettings> AppSettings { get; set; } 

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<BaseUser>()
                .Property(u => u.Statut)
                .HasConversion<string>();

            builder.Entity<Incident>()
                .Property(i => i.Statut)
                .HasConversion<string>();

            builder.Entity<Incident>()
                .Property(i => i.Priorite)
                .HasConversion<string>();

            //  l'héritage 
            builder.Entity<BaseUser>()
                .HasDiscriminator<string>("UserType")
                .HasValue<Responsable>("Responsable")
                .HasValue<Technicien>("Technicien")
                .HasValue<Utilisateur>("Utilisateur");

            // --- CONFIGURATION DES RELATIONS ---
            builder.Entity<Incident>(entity =>
            {
              
                entity.HasOne(incident => incident.CreePar)
                    .WithMany(user => user.IncidentsCrees)
                    .HasForeignKey(incident => incident.CreeParId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(incident => incident.PourUtilisateur)
                    .WithMany(user => user.IncidentsPourUtilisateur)
                    .HasForeignKey(incident => incident.PourUtilisateurId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(incident => incident.AffecteA)
                    .WithMany(tech => tech.IncidentsAttribues)
                    .HasForeignKey(incident => incident.AffecteAId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            builder.Entity<AppSettings>(entity =>
            {
                
                entity.HasKey(e => e.Id);

              
            });
              builder.Entity<Notification>(entity =>
    {
        entity.HasOne(n => n.User)
              .WithMany(u => u.Notifications)
              .HasForeignKey(n => n.UserId)
              .OnDelete(DeleteBehavior.Cascade); 
    });
           
        }
    }
}