using Microsoft.EntityFrameworkCore;
using PAC.Back_end.Domain.Entities;
//using PAC.Back_end.Infrastructure.Data.Migrations;
using System.Diagnostics.Metrics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PAC.Back_end.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<Oeuvre> Oeuvres { get; set; } = null!;
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Evaluation> Evaluations { get; set; } = null!;
    public DbSet<Domain.Entities.Vente> Ventes { get; set; } = null!;
    public DbSet<Domain.Entities.Enchere> Encheres { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureVenteInheritance(modelBuilder);

        ConfigureUser(modelBuilder);
        ConfigureOeuvre(modelBuilder);
        ConfigureVente(modelBuilder);
        ConfigureEnchere(modelBuilder);
        ConfigureEvaluation(modelBuilder);

        SeedUsers(modelBuilder);
        SeedOeuvres(modelBuilder);
        SeedVentes(modelBuilder);
        SeedEncheres(modelBuilder);
        SeedEvaluations(modelBuilder);
    }

    private void ConfigureUser(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(o => o.Id);

            entity.Property(o => o.Username)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(o => o.Password)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(o => o.Niveau)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(o => o.Email)
                .IsRequired();

            entity.HasIndex(u => u.Email)
                .IsUnique();

            entity.HasIndex(u => u.Username)
                .IsUnique();
        });
    }

    private void SeedUsers(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasData(
            new { Id = 1, Username = "admin", Email = "admin@test.com", Password = "hashed", Niveau = Niveau.Admin},
            new { Id = 2, Username = "user", Email = "user@test.com", Password = "hashed", Niveau = Niveau.User},
            new { Id = 3, Username = "artist", Email = "artist@test.com", Password = "hashed", Niveau = Niveau.Artist}
        );
    }


    private void ConfigureOeuvre(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Oeuvre>(entity =>
        {
            entity.HasKey(o => o.Id);

            entity.Property(o => o.ArtistId)
                .IsRequired();

            entity.HasOne(o => o.Artist)
                  .WithMany()
                  .HasForeignKey(o => o.ArtistId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.Property(o => o.Nom)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(o => o.Status)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(o => o.Prix)
                .HasColumnType("decimal(18,2)");

            entity.Property(o => o.Stock)
                .IsRequired();

            entity.Property(o => o.Type)
                .HasConversion<int>();

            entity.Property(o => o.Style)
                .HasConversion<int?>();
        });
    }

private void SeedOeuvres(ModelBuilder modelBuilder)
    {
        var mona = File.ReadAllBytes("../../PAC.CA.Frontend-master/PAC.Front-end.UI/wwwroot/images/oeuvres/Mona.jpg");
        var abstractImg = File.ReadAllBytes("../../PAC.CA.Frontend-master/PAC.Front-end.UI/wwwroot/images/oeuvres/Abstract.jpg");
        var sculpture = File.ReadAllBytes("../../PAC.CA.Frontend-master/PAC.Front-end.UI/wwwroot/images/oeuvres/Sculpture.jpg");

        modelBuilder.Entity<Oeuvre>().HasData(
            new
            {
                Id = 1,
                ArtistId = 3,
                Image = mona,
                Nom = "Mona Lisa Replica",
                Status = Status.Vendu,
                Prix = 1500.00m,
                Stock = 10,
                Type = OeuvreType.Peinture,
                Style = Style.Realisme,
                Description = "Replica of Mona Lisa"
            },
            new
            {
                Id = 2,
                ArtistId = 2,
                Image = mona,
                Nom = "Mona Lisa Replica",
                Status = Status.EnVente,
                Prix = 1500.00m,
                Stock = 10,
                Type = OeuvreType.Peinture,
                Style = Style.Realisme,
                Description = "Replica of Mona Lisa"
            }, new
            {
                Id = 3,
                ArtistId = 2,
                Image = mona,
                Nom = "Mona Lisa Replica",
                Status = Status.EnEnchere,
                Prix = 1500.00m,
                Stock = 1,
                Type = OeuvreType.Peinture,
                Style = Style.Realisme,
                Description = "Replica of Mona Lisa"
            }, new
            {
                Id = 4,
                ArtistId = 2,
                Image = mona,
                Nom = "Mona Lisa Replica",
                Status = Status.EnVente,
                Prix = 1500.00m,
                Stock = 10,
                Type = OeuvreType.Peinture,
                Style = Style.Realisme,
                Description = "Replica of Mona Lisa"
            }, new
            {
                Id = 5,
                ArtistId = 2,
                Image = mona,
                Nom = "Mona Lisa Replica",
                Status = Status.EnVente,
                Prix = 1500.00m,
                Stock = 10,
                Type = OeuvreType.Peinture,
                Style = Style.Realisme,
                Description = "Replica of Mona Lisa"
            }, new
            {
                Id = 6,
                ArtistId = 2,
                Image = mona,
                Nom = "Mona Lisa Replica",
                Status = Status.EnVente,
                Prix = 1500.00m,
                Stock = 10,
                Type = OeuvreType.Peinture,
                Style = Style.Realisme,
                Description = "Replica of Mona Lisa"
            }, new
            {
                Id = 7,
                ArtistId = 2,
                Image = mona,
                Nom = "Mona Lisa Replica",
                Status = Status.EnVente,
                Prix = 1500.00m,
                Stock = 10,
                Type = OeuvreType.Peinture,
                Style = Style.Realisme,
                Description = "Replica of Mona Lisa"
            },
            new
            {
                Id = 8,
                ArtistId = 2,
                Image = abstractImg,
                Nom = "Modern Abstract",
                Status = Status.EnVente,
                Prix = 800.00m,
                Stock = 5,
                Type = OeuvreType.Peinture,
                Style = Style.Abstrait,
                Description = "Colorful abstract painting"
            }
        );
    }

    private void ConfigureVente(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Domain.Entities.Vente>(entity =>
        {
            entity.HasKey(o => o.Id);

            entity.Property(o => o.UserId)
                .IsRequired();

            entity.Property(o => o.Quantity)
                .IsRequired();

            entity.Property(o => o.Status)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(o => o.Prix)
                .HasColumnType("decimal(18,2)");

            entity.Property(o => o.OeuvreId)
                .IsRequired();
        });
    }

    private void SeedVentes(ModelBuilder modelBuilder)
    {
       // modelBuilder.Entity<Domain.Entities.Vente>().HasData(
       //    new { Id = 1, UserId = 1, OeuvreId = 1, Quantity = 1, Status = StatusVente.EnAttentePaiement, Prix = 1500.00m, Date = new DateTime(2024, 1, 1) },
       //    new { Id = 2, UserId = 3, OeuvreId = 2, Quantity = 1, Status = StatusVente.Payee, Prix = 1500.00m, Date = new DateTime(2024, 1, 1) }
       //);
    }
    private void ConfigureEnchere(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Domain.Entities.Enchere>(entity =>
        {
            entity.Property(o => o.MiseMin)
                .IsRequired();

            entity.Property(o => o.DateDebut)
                .IsRequired();

            entity.Property(o => o.Duree)
                .IsRequired();

        });
    }

    private void SeedEncheres(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Domain.Entities.Enchere>().HasData(
            new
            {
                Id = 1,
                UserId = 1,
                OeuvreId = 3,
                Quantity = 1,
                Status = StatusVente.AuxEncheres,
                Date = new DateTime(2026, 5, 20),
                MiseMin = 100m,
                DateDebut = new DateTime(2026, 3, 20),
                Duree = TimeSpan.FromDays(60),
                Prix = (decimal?)null
            }
       );
    }

    private void ConfigureVenteInheritance(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Domain.Entities.Vente>()
            .HasDiscriminator<string>("TypeVente")
            .HasValue<Domain.Entities.Vente>("Vente")
            .HasValue<Domain.Entities.Enchere>("Enchere");
    }


    private void ConfigureEvaluation(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Evaluation>(entity =>
        {
            entity.HasKey(o => o.Id);

            entity.Property(o => o.UserId)
                .IsRequired();

            entity.Property(o => o.OeuvreId)
                .IsRequired();

            entity.Property(o => o.Score)
                .HasColumnType("int")
                .IsRequired();

            entity.Property(o => o.Comment)
                .HasMaxLength(255);

            entity.HasIndex(e => new { e.UserId, e.OeuvreId })
                .IsUnique();

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Oeuvre)
                .WithMany()
                .HasForeignKey(e => e.OeuvreId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
    private void SeedEvaluations(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Evaluation>().HasData(
            new { Id = 1, Score = 3, UserId = 1, OeuvreId = 1, Comment = "blabla" }
        );
    }
}
