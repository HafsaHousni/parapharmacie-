using System;
using System.Collections.Generic;

namespace parapharmacie2._0.Models;

public partial class Fournisseur
{
    public int IdFournisseur { get; set; }

    public string Nom { get; set; } = null!;

    public string? Contact { get; set; }

    public string? Email { get; set; }

    public string? Telephone { get; set; }

    public string? Adresse { get; set; }

    public virtual ICollection<CommandeFournisseur> CommandeFournisseurs { get; set; } = new List<CommandeFournisseur>();

    public virtual ICollection<Produit> Produits { get; set; } = new List<Produit>();
}
