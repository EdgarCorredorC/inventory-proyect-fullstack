using System;
using System.Collections.Generic;

namespace InventoryAPI;

public partial class Tbproduct
{
    public int Idproduct { get; set; }

    public string Nameproduct { get; set; } = null!;

    public int Stockproduct { get; set; }

    public virtual ICollection<Tbproductsmovement> Tbproductsmovements { get; set; } = new List<Tbproductsmovement>();
}
