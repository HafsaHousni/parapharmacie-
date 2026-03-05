using System;
using System.Collections.Generic;

namespace parapharmacie2._0.Models;

public partial class Produit
{
    public int IdProduit { get; set; }

    public string Reference { get; set; } = null!;

    public string Nom { get; set; } = null!;

    public string? Categorie { get; set; }

    public decimal Prix { get; set; }

    public int QuantiteEnStock { get; set; }

    public DateOnly? DateExpiration { get; set; }

    public int? IdFournisseur { get; set; }

    public string? Image { get; set; }

    public virtual ICollection<DetailCommande> DetailCommandes { get; set; } = new List<DetailCommande>();

    public virtual ICollection<DetailVente> DetailVentes { get; set; } = new List<DetailVente>();

    public virtual Fournisseur? IdFournisseurNavigation { get; set; }
}
