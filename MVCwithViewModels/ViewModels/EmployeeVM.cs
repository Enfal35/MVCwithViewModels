using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MVCwithDB.ViewModels;

public partial class EmployeeVM
{
    [Key]
    public int CalisanNo { get; set; }
    public string Soyad { get; set; } = null!;
    public string Ad { get; set; } = null!;
    public string? Unvan { get; set; }

}
