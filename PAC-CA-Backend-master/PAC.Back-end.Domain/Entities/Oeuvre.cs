using System.ComponentModel.DataAnnotations;

namespace PAC.Back_end.Domain.Entities;

public enum Status
{
    SousEvaluation,
    Rejete,
    Valide,
    EnVente,
    EnEnchere,
    Reserve,
    Vendu,
    EnPaiement,
    Paye,
    Livre
}

public enum Style
{
    Realisme,
    Impressionisme,
    Expressionisme,
    Abstrait,
    Surrealisme,
    PopArt,
    Minimalisme,
    ArtNouveau,
    PostImpressionisme,
    Renaissance,
    Symbolisme,
    Baroque,
    Romantisme,
    Ukiyoe,
    Cubisme,
    Autre
}

public enum OeuvreType   //Renamed to avoid conflict with System.Type
{
    Peinture,
    Photo,
    Sculpture,
    Dessin,
    Ceramique,
    Estampe
}

public class Oeuvre
{
    // Required by EF Core (private)
    private Oeuvre() { }

    public Oeuvre(int artistId, byte[] image,string nom, Status status, decimal prix, int stock, OeuvreType type, Style? style = null, string? description = null)
    {
        if (artistId < 0)
            throw new ArgumentException("Invalid userId.");

        SetNom(nom);
        SetStatus(status);
        SetPrix(prix);
        SetStock(stock);

        ArtistId = artistId;
        Image = image;
        Type = type;
        Style = style;
        Description = description;
    }

    public int Id { get; private set; }

    public int ArtistId { get; set; }

    public User Artist { get; set; } = null!;

    public byte[] Image { get; private set; }

    public string Nom { get; private set; } = default!;

    public Status Status { get; private set; } = default!;

    public decimal Prix { get; private set; }

    public int Stock { get; private set; }

    public string? Description { get; private set; }

    public Style? Style { get; private set; }

    public OeuvreType Type { get; private set; }

    // ========================
    // Business Behavior
    // ========================

    public void ChangeNom(string nom)
    {
        SetNom(nom);
    }

    public void ChangeStatus(Status status)
    {
        SetStatus(status);
    }
    public void UpdatePrice(decimal newPrice)
    {
        SetPrix(newPrice);
    }

    public void Restock(int quantity)
    {
        if (quantity <= 0)
            throw new InvalidOperationException("Quantity must be positive.");

        Stock += quantity;
    }

    public void DecreaseStock(int quantity)
    {
        if (quantity <= 0)
            throw new InvalidOperationException("Quantity must be positive.");

        if (quantity > Stock)
            throw new InvalidOperationException("Not enough stock available.");

        Stock -= quantity;
    }

    public void ChangeDescription(string? description)
    {
        Description = description;
    }

    // ========================
    // Private Validation
    // ========================

    private void SetNom(string nom)
    {
        if (string.IsNullOrWhiteSpace(nom) || nom.Length < 2)
            throw new ArgumentException("Nom must be at least 2 characters.");

        Nom = nom;
    }

    private void SetStatus(Status status)
    {
        if (!Enum.IsDefined(typeof(Status), status))
            throw new ArgumentException("Status is required.");

        Status = status;
    }

    private void SetPrix(decimal prix)
    {
        if (prix <= 0)
            throw new ArgumentException("Price must be positive.");

        Prix = prix;
    }

    private void SetStock(int stock)
    {
        if (stock < 0)
            throw new ArgumentException("Stock cannot be negative.");

        Stock = stock;
    }
}

