using System;
using System.Collections.Generic;

namespace parapharmacie2._0.Models;

public partial class CommandeFournisseur
{
    public int IdCommande { get; set; }

    public DateTime DateCommande { get; set; }

    public string Statut { get; set; } = null!;

    public int IdFournisseur { get; set; }

    public virtual ICollection<DetailCommande> DetailCommandes { get; set; } = new List<DetailCommande>();

    public virtual Fournisseur IdFournisseurNavigation { get; set; } = null!;
}
