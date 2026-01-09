using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using demo.Entities;

namespace demo.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Etudiant> Etudiants { get; set; }
        public DbSet<AnneeScolaire> AnneesScolaires { get; set; }
        public DbSet<Classe> Classes { get; set; }
        public DbSet<Inscription> Inscriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<Etudiant>(entity =>
            {
                entity.HasKey(e => e.Matricule)
                    .HasName("PK_Etudiants");
                
                entity.Property(e => e.Matricule)
                    .HasMaxLength(50)  
                    .IsRequired();
                    
                entity.Property(e => e.Nom)
                    .HasMaxLength(100)
                    .IsRequired();
                    
                entity.Property(e => e.Prenom)
                    .HasMaxLength(100)
                    .IsRequired();
            });

            modelBuilder.Entity<AnneeScolaire>(entity =>
            {
                entity.HasKey(a => a.Code)
                    .HasName("PK_AnneesScolaires");
                
                entity.Property(a => a.Code)
                    .HasMaxLength(50)  
                    .IsRequired();
                    
                entity.Property(a => a.Libelle)
                    .HasMaxLength(200)
                    .IsRequired();
                    
                entity.Property(a => a.Status)
                    .IsRequired();
            });

            modelBuilder.Entity<Classe>(entity =>
            {
                entity.HasKey(c => c.Code)
                    .HasName("PK_Classes");
                
                entity.Property(c => c.Code)
                    .HasMaxLength(50)  
                    .IsRequired();
                    
                entity.Property(c => c.Libelle)
                    .HasMaxLength(200)
                    .IsRequired();
            });

            modelBuilder.Entity<Inscription>(entity =>
            {
                entity.HasKey(i => i.Id)
                    .HasName("PK_Inscriptions");
                
                entity.Property(i => i.Id)
                    .ValueGeneratedOnAdd();
                    
                entity.Property(i => i.Date)
                    .IsRequired();
                    
                entity.Property(i => i.Montant)
                    .HasColumnType("decimal(18,2)")
                    .IsRequired();
                    
                entity.Property(i => i.EtudiantMatricule)
                    .HasMaxLength(50)
                    .IsRequired();
                    
                entity.Property(i => i.AnneeScolaireCode)
                    .HasMaxLength(50)
                    .IsRequired();
                    
                entity.Property(i => i.ClasseCode)
                    .HasMaxLength(50)
                    .IsRequired();


                entity.HasOne(i => i.Etudiant)
                    .WithMany(e => e.Inscriptions)
                    .HasForeignKey(i => i.EtudiantMatricule)
                    .HasConstraintName("FK_Inscriptions_Etudiants")
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(i => i.AnneeScolaire)
                    .WithMany(a => a.Inscriptions)
                    .HasForeignKey(i => i.AnneeScolaireCode)
                    .HasConstraintName("FK_Inscriptions_AnneesScolaires")
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(i => i.Classe)
                    .WithMany(c => c.Inscriptions)
                    .HasForeignKey(i => i.ClasseCode)
                    .HasConstraintName("FK_Inscriptions_Classes")
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}