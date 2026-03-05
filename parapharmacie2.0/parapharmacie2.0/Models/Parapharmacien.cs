using System;
using System.Collections.Generic;

namespace parapharmacie2._0.Models;

public partial class Parapharmacien
{
    public int ParapharmacienId { get; set; }

    public string Nom { get; set; } = null!;

    public string Email { get; set; } = null!;

    public byte[] CodeHash { get; set; } = null!;

    public DateTime DateCreation { get; set; }

    public byte[] CodeSalt { get; set; } = null!;
}
