using Microsoft.EntityFrameworkCore;
using VetCareApp.Models;

namespace VetCareApp.Data;

public class VetCareDbContext : DbContext
{
    public VetCareDbContext(DbContextOptions<VetCareDbContext> options) : base(options) { }

    public DbSet<Personne> Personnes => Set<Personne>();
    public DbSet<Proprietaire> Proprietaires => Set<Proprietaire>();
    public DbSet<Veterinaire> Veterinaires => Set<Veterinaire>();
    public DbSet<Animal> Animaux => Set<Animal>();
    public DbSet<Consultation> Consultations => Set<Consultation>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb);

        // TPC + mapping explicite
        mb.Entity<Personne>().UseTpcMappingStrategy();
        mb.Entity<Proprietaire>().ToTable("Proprietaires");
        mb.Entity<Veterinaire>().ToTable("Veterinaires");

        // Index uniques
        mb.Entity<Veterinaire>().HasIndex(v => v.Matricule).IsUnique();
        mb.Entity<Animal>().HasIndex(a => a.NumeroPuce).IsUnique()
            .HasFilter("[NumeroPuce] IS NOT NULL");

        // Restrict (pas de suppression en cascade)
        mb.Entity<Animal>().HasOne(a => a.Proprietaire).WithMany(p => p.Animaux)
            .HasForeignKey(a => a.ProprietaireId).OnDelete(DeleteBehavior.Restrict);

        mb.Entity<Consultation>().HasOne(c => c.Veterinaire).WithMany(v => v.Consultations)
            .HasForeignKey(c => c.VeterinaireId).OnDelete(DeleteBehavior.Restrict);

        mb.Entity<Consultation>().HasOne(c => c.Animal).WithMany(a => a.Consultations)
            .HasForeignKey(c => c.AnimalId).OnDelete(DeleteBehavior.Restrict);

        mb.Entity<Consultation>().Property(c => c.MontantTotal).HasColumnType("decimal(10,2)");
        mb.Entity<Consultation>().Property(c => c.Statut).HasConversion<int>();
    }
}