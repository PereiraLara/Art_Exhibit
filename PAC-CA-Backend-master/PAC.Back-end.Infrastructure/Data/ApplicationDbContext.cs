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
            new { Id = 4, Username = "tester", Email = "user@email.com", Password = "motdepasse", Niveau = Niveau.User },
            new { Id = 7, Username = "Léonard de Vinci", Email = "Vinci@email.com", Password = "hashed", Niveau = Niveau.User },
            new { Id = 10, Username = "Vincent van Gogh", Email = "vangogh@email.com", Password = "hashed", Niveau = Niveau.User },
            new { Id = 12, Username = "Auguste Rodin", Email = "rodin@email.com", Password = "hashed", Niveau = Niveau.User },
            new { Id = 13, Username = "Johannes Vermeer", Email = "vermeer@email.com", Password = "hashed", Niveau = Niveau.User },
            new { Id = 16, Username = "Gustav Klimt", Email = "klimt@email.com", Password = "hashed", Niveau = Niveau.User },
            new { Id = 18, Username = "Rembrandt", Email = "rembrandt@email.com", Password = "hashed", Niveau = Niveau.User },
            new { Id = 19, Username = "Jackson Pollock", Email = "pollock@email.com", Password = "hashed", Niveau = Niveau.User },


            new { Id = 2, Username = "Pablo Picasso", Email = "pablo@email.com", Password = "hashed", Niveau = Niveau.User },
            new { Id = 3, Username = "Eugène Delacroix", Email = "Delacroix@email.com", Password = "hashed", Niveau = Niveau.User },
            new { Id = 5, Username = "Théodore Géricault", Email = "Géricault@email.com", Password = "hashed", Niveau = Niveau.User },
            new { Id = 6, Username = "Claude Monet", Email = "Monet@email.com", Password = "hashed", Niveau = Niveau.User },
            new { Id = 8, Username = "Édouard Manet", Email = "Manet@email.com", Password = "hashed", Niveau = Niveau.User },
            new { Id = 9, Username = "Katsushika Hokusai", Email = "Hokusai@email.com", Password = "hashed", Niveau = Niveau.User },
            new { Id = 11, Username = "Salvador Dalí", Email = "dali@email.com", Password = "hashed", Niveau = Niveau.User },
            //new { Id = 14, Username = "Michel-Ange", Email = "michelange@email.com", Password = "hashed", Niveau = Niveau.User },
            new { Id = 15, Username = "Edvard Munch", Email = "munch@email.com", Password = "hashed", Niveau = Niveau.User },
            new { Id = 17, Username = "Sandro Botticelli", Email = "botticelli@email.com", Password = "hashed", Niveau = Niveau.User }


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
        var nuit = File.ReadAllBytes("../../PAC.CA.Frontend-master/PAC.Front-end.UI/wwwroot/images/oeuvres/Nuit.jpg");
        var penseur = File.ReadAllBytes("../../PAC.CA.Frontend-master/PAC.Front-end.UI/wwwroot/images/oeuvres/Penseur.jpg");
        var perle = File.ReadAllBytes("../../PAC.CA.Frontend-master/PAC.Front-end.UI/wwwroot/images/oeuvres/Perle.jpg");
        var baiser = File.ReadAllBytes("../../PAC.CA.Frontend-master/PAC.Front-end.UI/wwwroot/images/oeuvres/Baiser.jpg");
        var vue = File.ReadAllBytes("../../PAC.CA.Frontend-master/PAC.Front-end.UI/wwwroot/images/oeuvres/Vue.jpg");
        var fils = File.ReadAllBytes("../../PAC.CA.Frontend-master/PAC.Front-end.UI/wwwroot/images/oeuvres/Fils.jpg");
        var poles = File.ReadAllBytes("../../PAC.CA.Frontend-master/PAC.Front-end.UI/wwwroot/images/oeuvres/Poles.jpg");


        var guer = File.ReadAllBytes("../../PAC.CA.Frontend-master/PAC.Front-end.UI/wwwroot/images/oeuvres/Guernica.jpg");
        var lib = File.ReadAllBytes("../../PAC.CA.Frontend-master/PAC.Front-end.UI/wwwroot/images/oeuvres/Liberte.jpg");
        var meduse = File.ReadAllBytes("../../PAC.CA.Frontend-master/PAC.Front-end.UI/wwwroot/images/oeuvres/Meduse.jpg");
        var soleil = File.ReadAllBytes("../../PAC.CA.Frontend-master/PAC.Front-end.UI/wwwroot/images/oeuvres/Soleil.jpg");
        var dej = File.ReadAllBytes("../../PAC.CA.Frontend-master/PAC.Front-end.UI/wwwroot/images/oeuvres/Dejeuner.jpg");
        var vague = File.ReadAllBytes("../../PAC.CA.Frontend-master/PAC.Front-end.UI/wwwroot/images/oeuvres/Vague.jpg");
        var persistance = File.ReadAllBytes("../../PAC.CA.Frontend-master/PAC.Front-end.UI/wwwroot/images/oeuvres/Persistance.jpg");
        //var david = File.ReadAllBytes("../../PAC.CA.Frontend-master/PAC.Front-end.UI/wwwroot/images/oeuvres/David.jpg");
        //var reve = File.ReadAllBytes("../../PAC.CA.Frontend-master/PAC.Front-end.UI/wwwroot/images/oeuvres/Reve.jpg");
        var cri = File.ReadAllBytes("../../PAC.CA.Frontend-master/PAC.Front-end.UI/wwwroot/images/oeuvres/Cri.jpg");
        var venus = File.ReadAllBytes("../../PAC.CA.Frontend-master/PAC.Front-end.UI/wwwroot/images/oeuvres/Venus.jpg");
        var ronde = File.ReadAllBytes("../../PAC.CA.Frontend-master/PAC.Front-end.UI/wwwroot/images/oeuvres/Ronde.jpg");
        //var n1 = File.ReadAllBytes("../../PAC.CA.Frontend-master/PAC.Front-end.UI/wwwroot/images/oeuvres/N1.jpg");
        var tournesols = File.ReadAllBytes("../../PAC.CA.Frontend-master/PAC.Front-end.UI/wwwroot/images/oeuvres/Tournesols.jpg");
        var avignon = File.ReadAllBytes("../../PAC.CA.Frontend-master/PAC.Front-end.UI/wwwroot/images/oeuvres/Avignon.jpg");
        var bauer = File.ReadAllBytes("../../PAC.CA.Frontend-master/PAC.Front-end.UI/wwwroot/images/oeuvres/Bauer.jpg");


        modelBuilder.Entity<Oeuvre>().HasData(
            new
            {
                Id = 1,
                ArtistId = 5,
                Image = meduse,
                Nom = "Le radeau de la Méduse",
                Status = Status.EnEnchere,
                Prix = 80000.00m,
                Stock = 1,
                Type = OeuvreType.Peinture,
                Style = Style.Romantisme,
                Description = "Cette œuvre dramatique illustre le naufrage de la frégate Méduse et la lutte désespérée des survivants. Entre réalisme cru et composition monumentale, elle dénonce les injustices politiques de son époque et marque un tournant dans la peinture romantique."
            },
            new
            {
                Id = 2,
                ArtistId = 2,
                Image = guer,
                Nom = "Guernica",
                Status = Status.EnVente,
                Prix = 25000.00m,
                Stock = 3,
                Type = OeuvreType.Peinture,
                Style = Style.Cubisme,
                Description = "Œuvre majeure du XXe siècle, elle dénonce les horreurs de la guerre à travers une composition fragmentée et monochrome. Picasso y exprime la souffrance humaine face à la violence et au chaos."
            },
            new
            {
                Id = 3,
                ArtistId = 7,
                Image = mona,
                Nom = "Mona Lisa",
                Status = Status.EnEnchere,
                Prix = 120000.00m,
                Stock = 1,
                Type = OeuvreType.Peinture,
                Style = Style.Renaissance,
                Description = "Portrait emblématique de la Renaissance, la Joconde fascine par son regard énigmatique et son sourire subtil. Léonard de Vinci y démontre une maîtrise exceptionnelle du sfumato et de la profondeur."
            },
            new
            {
                Id = 4,
                ArtistId = 3,
                Image = lib,
                Nom = "La Liberté guidant le peuple",
                Status = Status.EnVente,
                Prix = 18000.00m,
                Stock = 2,
                Type = OeuvreType.Peinture,
                Style = Style.Romantisme,
                Description = "Le tableau exalte l’élan révolutionnaire du peuple uni derrière la Liberté. À la fois politique et symbolique, il incarne la lutte pour les droits et la souveraineté populaire."
            },
            new
            {
                Id = 5,
                ArtistId = 6,
                Image = soleil,
                Nom = "Impression, soleil levant",
                Status = Status.EnVente,
                Prix = 12000.00m,
                Stock = 5,
                Type = OeuvreType.Peinture,
                Style = Style.Impressionisme,
                Description = "Cette œuvre capture l’atmosphère brumeuse d’un port au lever du soleil. Elle marque la naissance de l’impressionnisme par sa touche libre et sa lumière vibrante."
            },
        new
        {
            Id = 6,
            ArtistId = 8,
            Image = dej,
            Nom = "Le Déjeuner sur l'herbe",
            Status = Status.EnVente,
            Prix = 14000.00m,
            Stock = 3,
            Type = OeuvreType.Peinture,
            Style = Style.Realisme,
            Description = "Scène moderne et provocatrice, elle rompt avec les conventions académiques en mêlant nudité et vie contemporaine. Elle annonce les évolutions artistiques vers l’impressionnisme."
        },
        new
        {
            Id = 7,
            ArtistId = 9,
            Image = vague,
            Nom = "La Grande Vague de Kanagawa",
            Status = Status.EnVente,
            Prix = 9000.00m,
            Stock = 8,
            Type = OeuvreType.Estampe,
            Style = Style.Ukiyoe,
            Description = "Cette estampe japonaise représente une vague gigantesque menaçant des pêcheurs, avec le mont Fuji en arrière-plan. Elle incarne la puissance de la nature et l’esthétique du mouvement propre à l’art ukiyo-e."
        },
        new
        {
            Id = 8,
            ArtistId = 10,
            Image = nuit,
            Nom = "La Nuit étoilée",
            Status = Status.EnVente,
            Prix = 20000.00m,
            Stock = 4,
            Type = OeuvreType.Peinture,
            Style = Style.PostImpressionisme,
            Description = "Cette œuvre tourbillonnante traduit les émotions intenses de Van Gogh à travers un ciel nocturne vibrant. Elle illustre une vision subjective du monde, marquant une étape majeure vers l’expressionnisme."
        },

        new
        {
            Id = 9,
            ArtistId = 11,
            Image = persistance,
            Nom = "La Persistance de la mémoire",
            Status = Status.EnVente,
            Prix = 17000.00m,
            Stock = 3,
            Type = OeuvreType.Peinture,
            Style = Style.Surrealisme,
            Description = "Avec ses montres molles, Dalí explore la perception du temps et du rêve. L’œuvre, à la fois étrange et fascinante, incarne l’imaginaire du surréalisme."
        },
        new
        {
            Id = 10,
            ArtistId = 12,
            Image = penseur,
            Nom = "Le Penseur",
            Status = Status.EnEnchere,
            Prix = 50000.00m,
            Stock = 1,
            Type = OeuvreType.Sculpture,
            Style = Style.Realisme,
            Description = "Symbole universel de la réflexion, cette sculpture représente un homme plongé dans ses pensées. Rodin y exprime la puissance du corps et de l’esprit humain."
        },
        new
        {
            Id = 11,
            ArtistId = 13,
            Image = perle,
            Nom = "La Jeune fille à la perle",
            Status = Status.EnVente,
            Prix = 22000.00m,
            Stock = 2,
            Type = OeuvreType.Peinture,
            Style = Style.Baroque,
            Description = "Portrait délicat et lumineux, cette œuvre capte un instant suspendu. Le regard et la lumière donnent une profondeur émotionnelle remarquable."
        },
        //new
        //{
        //    Id = 12,
        //    ArtistId = 14,
        //    Image = david,
        //    Nom = "David",
        //    Status = Status.EnEnchere,
        //    Prix = 100000.00m,
        //    Stock = 1,
        //    Type = OeuvreType.Sculpture,
        //    Style = Style.Renaissance,
        //    Description = "Chef-d’œuvre de la sculpture, le David incarne l’idéal de beauté et de perfection humaine. Il symbolise la force et la maîtrise de la Renaissance."
        //},
        //new
        //{
        //    Id = 13,
        //    ArtistId = 10,
        //    Image = ,
        //    Nom = "Champ de blé aux corbeaux",
        //    Status = Status.EnVente,
        //    Prix = 18000.00m,
        //    Stock = 3,
        //    Type = OeuvreType.Peinture,
        //    Style = Style.PostImpressionisme,
        //    Description = "Paysage intense et dramatique, cette œuvre reflète les tourments de Van Gogh. Les contrastes et les couleurs traduisent une forte charge émotionnelle."
        //},
        //new
        //{
        //    Id = 14,
        //    ArtistId = 11,
        //    Image = reve,
        //    Nom = "Le Rêve",
        //    Status = Status.EnVente,
        //    Prix = 16000.00m,
        //    Stock = 2,
        //    Type = OeuvreType.Peinture,
        //    Style = Style.Surrealisme,
        //    Description = "Dalí plonge dans l’inconscient à travers des formes oniriques et déformées. L’œuvre explore les limites entre réalité et imagination."
        //},
        new
        {
            Id = 15,
            ArtistId = 15,
            Image = cri,
            Nom = "Le Cri",
            Status = Status.EnVente,
            Prix = 19000.00m,
            Stock = 3,
            Type = OeuvreType.Peinture,
            Style = Style.Expressionisme,
            Description = "Cette œuvre emblématique exprime l’angoisse humaine à travers une figure déformée et un paysage tourmenté. Elle symbolise l’anxiété moderne."
        },
        new
        {
        Id = 16,
            ArtistId = 16,
            Image = baiser,
            Nom = "Le Baiser",
            Status = Status.EnVente,
            Prix = 21000.00m,
            Stock = 2,
            Type = OeuvreType.Peinture,
            Style = Style.Symbolisme,
            Description = "Cette œuvre dorée célèbre l’amour et l’intimité à travers une composition richement décorée. Elle incarne l’élégance et la sensualité du symbolisme."
        },
        new
        {
            Id = 17,
            ArtistId = 17,
            Image = venus,
            Nom = "La Naissance de Vénus",
            Status = Status.EnEnchere,
            Prix = 90000.00m,
            Stock = 1,
            Type = OeuvreType.Peinture,
            Style = Style.Renaissance,
            Description = "Cette œuvre mythologique représente la déesse Vénus émergeant des flots. Elle incarne l’idéal de beauté et l’harmonie de la Renaissance italienne."
        },
        new
        {
            Id = 18,
            ArtistId = 18,
            Image = ronde,
            Nom = "La Ronde de nuit",
            Status = Status.EnVente,
            Prix = 30000.00m,
            Stock = 2,
            Type = OeuvreType.Peinture,
            Style = Style.Baroque,
            Description = "Cette scène dynamique met en lumière une milice urbaine dans une composition dramatique. Le jeu d’ombre et de lumière est caractéristique de Rembrandt."
        },
        //new
        //{
        //    Id = 19,
        //    ArtistId = 19,
        //    Image = n1,
        //    Nom = "Number 1",
        //    Status = Status.EnVente,
        //    Prix = 16000.00m,
        //    Stock = 5,
        //    Type = OeuvreType.Peinture,
        //    Style = Style.Abstrait,
        //    Description = "Cette œuvre illustre la technique du dripping, où la peinture est projetée sur la toile. Elle exprime un mouvement libre et spontané."
        //},
        new
        {
            Id = 20,
            ArtistId = 10,
            Image = tournesols,
            Nom = "Les Tournesols",
            Status = Status.EnVente,
            Prix = 17000.00m,
            Stock = 4,
            Type = OeuvreType.Peinture,
            Style = Style.PostImpressionisme,
            Description = "Cette série de natures mortes met en valeur la lumière et la couleur à travers des fleurs éclatantes, emblématiques du style de Van Gogh."
        },
        new
        {
            Id = 21,
            ArtistId = 2,
            Image = avignon,
            Nom = "Les Demoiselles d'Avignon",
            Status = Status.EnEnchere,
            Prix = 85000.00m,
            Stock = 1,
            Type = OeuvreType.Peinture,
            Style = Style.Cubisme,
            Description = "Cette œuvre révolutionnaire marque une rupture avec la perspective traditionnelle et ouvre la voie au cubisme."
        },
        new
        {
            Id = 22,
            ArtistId = 13,
            Image = vue,
            Nom = "Vue de Delft",
            Status = Status.EnVente,
            Prix = 24000.00m,
            Stock = 2,
            Type = OeuvreType.Peinture,
            Style = Style.Baroque,
            Description = "Ce paysage urbain se distingue par sa lumière douce et sa précision. Il reflète le calme et l’harmonie de la ville hollandaise."
        },
        new
        {
            Id = 23,
            ArtistId = 16,
            Image = bauer,
            Nom = "Portrait d'Adele Bloch-Bauer",
            Status = Status.EnEnchere,
            Prix = 95000.00m,
            Stock = 1,
            Type = OeuvreType.Peinture,
            Style = Style.Symbolisme,
            Description = "Ce portrait somptueux mêle ornementation et réalisme. Il incarne le raffinement et la richesse artistique de Klimt."
        },
        new
        {
            Id = 24,
            ArtistId = 18,
            Image = fils,
            Nom = "Le Retour du fils prodigue",
            Status = Status.EnVente,
            Prix = 28000.00m,
            Stock = 2,
            Type = OeuvreType.Peinture,
            Style = Style.Baroque,
            Description = "Cette œuvre poignante illustre le pardon et la compassion à travers une scène biblique émotive."
        },
        new
        {
            Id = 25,
            ArtistId = 19,
            Image = poles,
            Nom = "Blue Poles",
            Status = Status.EnVente,
            Prix = 20000.00m,
            Stock = 3,
            Type = OeuvreType.Peinture,
            Style = Style.Abstrait,
            Description = "Composition abstraite marquée par des lignes verticales dynamiques, elle illustre l’énergie et le chaos maîtrisé du style de Pollock."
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
                OeuvreId = 1, // Méduse
                Quantity = 1,
                Status = StatusVente.AuxEncheres,
                Date = new DateTime(2026, 4, 15),
                MiseMin = 30000m,
                DateDebut = new DateTime(2026, 3, 15),
                Duree = TimeSpan.FromDays(30),
                Prix = (decimal?)null
            },
            new
            {
                Id = 2,
                UserId = 1,
                OeuvreId = 3, // Mona Lisa
                Quantity = 1,
                Status = StatusVente.AuxEncheres,
                Date = new DateTime(2026, 6, 1),
                MiseMin = 50000m,
                DateDebut = new DateTime(2026, 3, 20),
                Duree = TimeSpan.FromDays(90),
                Prix = (decimal?)null
            },
            new
            {
                Id = 3,
                UserId = 1,
                OeuvreId = 10, // Le Penseur
                Quantity = 1,
                Status = StatusVente.AuxEncheres,
                Date = new DateTime(2026, 4, 10),
                MiseMin = 20000m,
                DateDebut = new DateTime(2026, 3, 10),
                Duree = TimeSpan.FromDays(30),
                Prix = (decimal?)null
            },
            //new
            //{
            //    Id = 4,
            //    UserId = 1,
            //    OeuvreId = 12, // David
            //    Quantity = 1,
            //    Status = StatusVente.AuxEncheres,
            //    Date = new DateTime(2026, 5, 1),
            //    MiseMin = 40000m,
            //    DateDebut = new DateTime(2026, 3, 1),
            //    Duree = TimeSpan.FromDays(60),
            //    Prix = (decimal?)null
            //},
            new
            {
                Id = 5,
                UserId = 1,
                OeuvreId = 17, // Naissance de Venus
                Quantity = 1,
                Status = StatusVente.AuxEncheres,
                Date = new DateTime(2026, 4, 20),
                MiseMin = 35000m,
                DateDebut = new DateTime(2026, 3, 20),
                Duree = TimeSpan.FromDays(30),
                Prix = (decimal?)null
            },
            new
            {
                Id = 6,
                UserId = 1,
                OeuvreId = 21, // Demoiselles d'Avignon
                Quantity = 1,
                Status = StatusVente.AuxEncheres,
                Date = new DateTime(2026, 4, 25),
                MiseMin = 40000m,
                DateDebut = new DateTime(2026, 3, 25),
                Duree = TimeSpan.FromDays(30),
                Prix = (decimal?)null
            },
            new
            {
                Id = 7,
                UserId = 1,
                OeuvreId = 23, // Bauers
                Quantity = 1,
                Status = StatusVente.AuxEncheres,
                Date = new DateTime(2026, 5, 10),
                MiseMin = 45000m,
                DateDebut = new DateTime(2026, 3, 10),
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

    }
}
