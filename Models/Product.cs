using System;
using System.Collections.Generic;

namespace DFA_EF_COREMVC.Models;

public partial class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal Price { get; set; }
}
