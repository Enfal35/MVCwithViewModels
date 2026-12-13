using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MVCwithDB.ViewModels;

public partial class SupplierVM
{
    [Key]
    public int TedarikciNo { get; set; }

    public string SirketAd { get; set; } = null!;

    public string? Yetkili { get; set; }

    public string? Unvan { get; set; }

    public string? Adres { get; set; }

    public string? Sehir { get; set; }

    public string? PostaKodu { get; set; }

    public string? Ulke { get; set; }

    public string? Telefon { get; set; }

    public string? Fax { get; set; }

}
