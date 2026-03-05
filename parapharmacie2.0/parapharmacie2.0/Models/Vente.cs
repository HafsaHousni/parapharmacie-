using System;
using System.Collections.Generic;

namespace parapharmacie2._0.Models;

public partial class Vente
{
    public int IdVente { get; set; }

    public DateTime DateVente { get; set; }

    public decimal Total { get; set; }

    public decimal? Remise { get; set; }

    public int? IdClient { get; set; }

    public virtual ICollection<DetailVente> DetailVentes { get; set; } = new List<DetailVente>();

    public virtual Client? IdClientNavigation { get; set; }
}
