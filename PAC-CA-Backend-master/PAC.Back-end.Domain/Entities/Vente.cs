using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Back_end.Domain.Entities;

public enum StatusVente
{
    EnAttentePaiement,
    Payee,
    Annulee,
    AuxEncheres
}
public class Vente
{
    // Parameterless constructor accessible to derived classes (e.g., EF proxy / entity materialization)
    protected Vente() { } // EF

    public Vente(int userId, int oeuvreId,int quantity, StatusVente status, decimal? prix)
    {
        if (userId < 0)
            throw new ArgumentException("Invalid userId.");

        if (oeuvreId <= 0)
            throw new ArgumentException("Invalid oeuvreId.");

        SetStatus(status);

        Prix = prix;
        UserId = userId;
        OeuvreId = oeuvreId;
        Quantity = quantity;
        Date = DateTime.UtcNow;
    }

    public int Id { get; private set; }
    public StatusVente Status { get; private set; } = default!;
    public int UserId { get; set; } 
    public int OeuvreId { get; private set; }
    public int Quantity { get; private set; }
    public decimal? Prix { get; private set; }


    public DateTime Date { get; private set; } = DateTime.UtcNow;


    // Navigation properties
    public User User { get; private set; } = null!;
    public Oeuvre Oeuvre { get; private set; } = null!;

    // ========================
    // Business Behavior
    // ========================

    public void ChangeStatus(StatusVente newStatus)
    {
        if (Status == StatusVente.Annulee)
            throw new InvalidOperationException("Cannot modify cancelled sale.");

        if (Status == StatusVente.Payee && newStatus == StatusVente.EnAttentePaiement)
            throw new InvalidOperationException("Invalid transition.");

        SetStatus(newStatus);
    }

    // ========================
    // Private Validation
    // ========================

    private void SetStatus(StatusVente status)
    {
        if (!Enum.IsDefined(typeof(StatusVente), status))
            throw new ArgumentException("Status is required.");

        Status = status;
    }

}
