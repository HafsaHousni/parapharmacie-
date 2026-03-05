using System;
using System.Collections.Generic;

namespace parapharmacie2._0.Models;

public partial class DetailCommande
{
    public int IdDetailCommande { get; set; }

    public int IdCommande { get; set; }

    public int IdProduit { get; set; }

    public int QuantiteCommandee { get; set; }

    public decimal PrixUnitaire { get; set; }

    public virtual CommandeFournisseur IdCommandeNavigation { get; set; } = null!;

    public virtual Produit IdProduitNavigation { get; set; } = null!;
}
