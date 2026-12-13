using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MVCwithDB.ViewModels;

public partial class CategoryVM
{
    [Key]
    public int KategoriNo { get; set; }
    public string KategoriAd { get; set; } = null!;
    public string? Aciklama { get; set; }

}
