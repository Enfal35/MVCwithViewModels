using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MVCwithDB.ViewModels;

public partial class ShipperVM
{
    [Key]
    public int KargoNo { get; set; }

    public string KargoAd { get; set; } = null!;

    public string? Telefon { get; set; }
}
