using System;
using System.Collections.Generic;

namespace parapharmacie2._0.Models;

public partial class DetailVente
{
    public int IdDetailVente { get; set; }

    public int IdVente { get; set; }

    public int IdProduit { get; set; }

    public int Quantite { get; set; }

    public decimal PrixUnitaire { get; set; }

    public virtual Produit IdProduitNavigation { get; set; } = null!;

    public virtual Vente IdVenteNavigation { get; set; } = null!;
}
