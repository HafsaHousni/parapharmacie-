using System;
using System.Collections.Generic;

namespace parapharmacie2._0.Models;

public partial class Client
{
    public int IdClient { get; set; }

    public string Nom { get; set; } = null!;

    public string? Prenom { get; set; }

    public string? Telephone { get; set; }

    public string? Email { get; set; }

    public string? Adresse { get; set; }

    public int? PointsFidelite { get; set; }

    public string? ResetToken { get; set; }

    public DateTime? TokenExpiration { get; set; }

    public string? CodeReset { get; set; }

    public virtual ICollection<Vente> Ventes { get; set; } = new List<Vente>();
}
