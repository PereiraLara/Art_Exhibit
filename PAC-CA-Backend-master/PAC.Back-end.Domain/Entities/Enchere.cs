using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Back_end.Domain.Entities;

public class Enchere : Vente
{
    private Enchere() { } // EF

    public Enchere(int oeuvreId, TimeSpan duree, decimal miseMin, decimal? prix, int? userId = 0) : base(userId ?? 0, oeuvreId, 1, StatusVente.AuxEncheres, prix ?? null)
    {
        SetMiseMin(miseMin);

        Duree = duree;
        DateDebut = DateTime.UtcNow;
    }
    public decimal MiseMin { get; set; }
    public DateTime DateDebut { get; set; } = DateTime.UtcNow;
    public TimeSpan Duree { get; set; }


    // ========================
    // Business Behavior
    // ========================

    public void ChangeMiseMin(decimal newMise, int userId)
    {
        if (IsFinished())
            throw new InvalidOperationException("Auction finished.");

        if (newMise <= MiseMin)
            throw new InvalidOperationException("Bid must be higher than current bid.");

        if (Prix.HasValue && newMise >= Prix.Value)
            throw new InvalidOperationException("Reserve price reached.");

        SetMiseMin(newMise);
        UserId = userId;
    }


    // ========================
    // Private Validation
    // ========================

    private void SetMiseMin(decimal newMise)
    {
        if (newMise <= 0)
            throw new ArgumentException("Mise must be greater than 0.");

        MiseMin = newMise;
    }
    public bool IsFinished()
    {
        return DateTime.UtcNow > DateDebut + Duree;
    }
}
