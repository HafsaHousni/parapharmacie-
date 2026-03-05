using Microsoft.EntityFrameworkCore;
using parapharmacie2._0.Models;

namespace parapharmacie2._0.Models
{
    public partial class ParapharmacieDbContext : DbContext
    {
        public ParapharmacieDbContext(
            DbContextOptions<ParapharmacieDbContext> options)
            : base(options)
        {
        }

        // ===================== DbSets =====================

        public virtual DbSet<Client> Clients { get; set; }
        public virtual DbSet<CommandeFournisseur> CommandeFournisseurs { get; set; }
        public virtual DbSet<DetailCommande> DetailCommandes { get; set; }
        public virtual DbSet<DetailVente> DetailVentes { get; set; }
        public virtual DbSet<Fournisseur> Fournisseurs { get; set; }
        public virtual DbSet<Parapharmacien> Parapharmaciens { get; set; }
        public virtual DbSet<Produit> Produits { get; set; }
        public virtual DbSet<Vente> Ventes { get; set; }

        // ===================== Model Creating =====================

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ===================== Client =====================
            modelBuilder.Entity<Client>(entity =>
            {
                entity.HasKey(e => e.IdClient);
                entity.ToTable("Client");

                entity.Property(e => e.Nom).HasMaxLength(100);
                entity.Property(e => e.Prenom).HasMaxLength(100);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.Telephone).HasMaxLength(50);
                entity.Property(e => e.Adresse).HasMaxLength(255);
                entity.Property(e => e.CodeReset).HasMaxLength(100);
                entity.Property(e => e.ResetToken).HasMaxLength(255);
                entity.Property(e => e.TokenExpiration).HasColumnType("datetime");
                entity.Property(e => e.PointsFidelite).HasDefaultValue(0);
            });

            // ===================== Fournisseur =====================
            modelBuilder.Entity<Fournisseur>(entity =>
            {
                entity.HasKey(e => e.IdFournisseur);
                entity.ToTable("Fournisseur");

                entity.Property(e => e.Nom).HasMaxLength(200);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.Telephone).HasMaxLength(50);
                entity.Property(e => e.Adresse).HasMaxLength(255);
                entity.Property(e => e.Contact).HasMaxLength(100);
            });

            // ===================== Produit =====================
            modelBuilder.Entity<Produit>(entity =>
            {
                entity.HasKey(e => e.IdProduit);
                entity.ToTable("Produit");

                entity.Property(e => e.Reference).HasMaxLength(100);
                entity.Property(e => e.Nom).HasMaxLength(200);
                entity.Property(e => e.Categorie).HasMaxLength(100);
                entity.Property(e => e.Image).HasMaxLength(255);
                entity.Property(e => e.Prix).HasColumnType("decimal(18,2)");

                entity.HasOne(d => d.IdFournisseurNavigation)
                      .WithMany(p => p.Produits)
                      .HasForeignKey(d => d.IdFournisseur)
                      .HasConstraintName("FK_Produit_Fournisseur");
            });

            // ===================== Commande Fournisseur =====================
            modelBuilder.Entity<CommandeFournisseur>(entity =>
            {
                entity.HasKey(e => e.IdCommande);
                entity.ToTable("CommandeFournisseur");

                entity.Property(e => e.DateCommande)
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Statut)
                      .HasMaxLength(50)
                      .HasDefaultValue("En attente");

                entity.HasOne(d => d.IdFournisseurNavigation)
                      .WithMany(p => p.CommandeFournisseurs)
                      .HasForeignKey(d => d.IdFournisseur)
                      .OnDelete(DeleteBehavior.ClientSetNull);
            });

            // ===================== Detail Commande =====================
            modelBuilder.Entity<DetailCommande>(entity =>
            {
                entity.HasKey(e => e.IdDetailCommande);
                entity.ToTable("DetailCommande");

                entity.Property(e => e.PrixUnitaire)
                      .HasColumnType("decimal(18,2)");

                entity.HasOne(d => d.IdCommandeNavigation)
                      .WithMany(p => p.DetailCommandes)
                      .HasForeignKey(d => d.IdCommande);

                entity.HasOne(d => d.IdProduitNavigation)
                      .WithMany(p => p.DetailCommandes)
                      .HasForeignKey(d => d.IdProduit);
            });

            // ===================== Vente =====================
            modelBuilder.Entity<Vente>(entity =>
            {
                entity.HasKey(e => e.IdVente);
                entity.ToTable("Vente");

                entity.Property(e => e.DateVente)
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Total).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Remise).HasColumnType("decimal(18,2)");

                entity.HasOne(d => d.IdClientNavigation)
                      .WithMany(p => p.Ventes)
                      .HasForeignKey(d => d.IdClient);
            });

            // ===================== Detail Vente =====================
            modelBuilder.Entity<DetailVente>(entity =>
            {
                entity.HasKey(e => e.IdDetailVente);
                entity.ToTable("DetailVente");

                entity.Property(e => e.PrixUnitaire)
                      .HasColumnType("decimal(18,2)");

                entity.HasOne(d => d.IdProduitNavigation)
                      .WithMany(p => p.DetailVentes)
                      .HasForeignKey(d => d.IdProduit);

                entity.HasOne(d => d.IdVenteNavigation)
                      .WithMany(p => p.DetailVentes)
                      .HasForeignKey(d => d.IdVente);
            });
        }
    }
}
