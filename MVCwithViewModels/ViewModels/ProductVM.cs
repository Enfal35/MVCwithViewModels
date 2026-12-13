using MVCwithDB.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MVCwithDB.ViewModels;

public partial class ProductVM
{
    [Key]
    public int UrunNo { get; set; }
    public string UrunAd { get; set; } = null!;
    public int? TedarikciNo { get; set; }
    public int? KategoriNo { get; set; }
    public decimal? Fiyat { get; set; }
    public short? StokAdet { get; set; }
    public Category category { get; set; } = null!;
    public Supplier supplier { get; set; } = null!;
}
