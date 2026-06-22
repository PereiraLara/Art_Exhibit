using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Front_end.Application.DTOs;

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

public enum OeuvreType
{
    Peinture,
    Photo,
    Sculpture,
    Dessin,
    Ceramique,
    Estampe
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

public enum StatusVente
{
    EnAttentePaiement,
    Payee,
    Annulee,
    AuxEncheres
}

public enum Niveau
{
    Admin,
    User,
    Artist
}

public class ErrorResponse
{
    public string Message { get; set; } = "";
}
